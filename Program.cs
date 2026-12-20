using QuizApp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<QuizService>();

var app = builder.Build();

app.UseDefaultFiles();   // serves wwwroot/index.html at "/"
app.UseStaticFiles();

// Start a new quiz: returns a session id and the questions (no correct answers).
app.MapPost("/api/quiz/start", (QuizService quiz) => Results.Ok(quiz.Start()));

// Submit one answer; the server validates it and reveals the correct option.
app.MapPost("/api/quiz/{sessionId}/answer", (string sessionId, AnswerRequest req, QuizService quiz) =>
{
    var (result, error) = quiz.Answer(sessionId, req);
    return result is null ? Results.BadRequest(new { error }) : Results.Ok(result);
});

// Final score, calculated on the server.
app.MapGet("/api/quiz/{sessionId}/result", (string sessionId, QuizService quiz) =>
{
    var result = quiz.GetResult(sessionId);
    return result is null ? Results.NotFound(new { error = "Session not found." }) : Results.Ok(result);
});

app.Run();
