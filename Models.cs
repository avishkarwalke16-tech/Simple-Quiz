namespace QuizApp;

// Internal question: includes the correct answer. Never sent to the client.
public record Question(int Id, string Text, string[] Options, int CorrectIndex);

// What the client receives: no correct answer.
public record QuestionDto(int Id, string Text, string[] Options);

public record StartResponse(string SessionId, int Total, List<QuestionDto> Questions);

public record AnswerRequest(int QuestionId, int SelectedIndex);

public record AnswerResult(bool IsCorrect, int CorrectIndex);

public record QuizResult(int Score, int Total, int Answered, double Percentage);
