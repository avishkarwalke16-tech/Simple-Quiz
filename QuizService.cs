using System.Collections.Concurrent;

namespace QuizApp;

public class QuizService
{
    private class Session
    {
        public Dictionary<int, int> Answers { get; } = new(); // questionId -> selectedIndex
        public object Lock { get; } = new();
    }

    private readonly ConcurrentDictionary<string, Session> _sessions = new();

    private static readonly List<Question> Questions = new()
    {
        new(1, "Which keyword is used to define a constant in C#?",
            new[] { "readonly", "const", "static", "final" }, 1),
        new(2, "Which of these is NOT a C# value type?",
            new[] { "int", "struct", "string", "bool" }, 2),
        new(3, "What does JSON stand for?",
            new[] { "JavaScript Object Notation", "Java Standard Object Naming", "JavaScript Online Network", "Joined Script Object Node" }, 0),
        new(4, "Which HTTP method is normally used to create a new resource?",
            new[] { "GET", "DELETE", "POST", "HEAD" }, 2),
        new(5, "In JavaScript, which method adds an element to the end of an array?",
            new[] { "push()", "pop()", "shift()", "unshift()" }, 0),
        new(6, "Which company developed the C# language?",
            new[] { "Oracle", "Microsoft", "Google", "Apple" }, 1),
        new(7, "What does the 'async' keyword allow a method to do in C#?",
            new[] { "Run only on a separate machine", "Use 'await' for non-blocking operations", "Skip compilation", "Become static automatically" }, 1),
        new(8, "Which JavaScript function is used to make network requests in modern browsers?",
            new[] { "request()", "ajaxCall()", "fetch()", "httpGet()" }, 2),
    };

    public StartResponse Start()
    {
        var id = Guid.NewGuid().ToString("N");
        _sessions[id] = new Session();

        var dtos = Questions
            .Select(q => new QuestionDto(q.Id, q.Text, q.Options))
            .ToList();

        return new StartResponse(id, dtos.Count, dtos);
    }

    public (AnswerResult? Result, string? Error) Answer(string sessionId, AnswerRequest req)
    {
        if (!_sessions.TryGetValue(sessionId, out var session))
            return (null, "Session not found.");

        var question = Questions.FirstOrDefault(q => q.Id == req.QuestionId);
        if (question is null)
            return (null, "Question not found.");

        if (req.SelectedIndex < 0 || req.SelectedIndex >= question.Options.Length)
            return (null, "Invalid option.");

        lock (session.Lock)
        {
            // Each question can only be answered once per session.
            if (session.Answers.ContainsKey(question.Id))
                return (null, "Question already answered.");

            session.Answers[question.Id] = req.SelectedIndex;
        }

        var correct = req.SelectedIndex == question.CorrectIndex;
        return (new AnswerResult(correct, question.CorrectIndex), null);
    }

    public QuizResult? GetResult(string sessionId)
    {
        if (!_sessions.TryGetValue(sessionId, out var session))
            return null;

        lock (session.Lock)
        {
            var score = session.Answers.Count(a =>
                Questions.First(q => q.Id == a.Key).CorrectIndex == a.Value);
            var total = Questions.Count;
            var pct = total == 0 ? 0 : Math.Round(score * 100.0 / total, 1);
            return new QuizResult(score, total, session.Answers.Count, pct);
        }
    }
}
