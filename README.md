# Simple Quiz App

A multiple-choice quiz with a C# (ASP.NET Core) backend and a vanilla JavaScript frontend.

## Features
- Questions are served **without** the correct answers.
- The server validates every submission and calculates the final score.
- The frontend handles question transitions, a progress bar, answer feedback and a results screen.

## Run locally
```bash
dotnet run
```
Then open the URL printed in the terminal (e.g. http://localhost:5000).

## API
| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/quiz/start` | Create a session, get questions (no answers) |
| POST | `/api/quiz/{sessionId}/answer` | Submit `{ questionId, selectedIndex }`, get `{ isCorrect, correctIndex }` |
| GET | `/api/quiz/{sessionId}/result` | Get `{ score, total, percentage }` |

## Project structure
```
QuizApp/
├── Program.cs        # endpoints
├── QuizService.cs    # questions, validation, scoring
├── Models.cs         # records / DTOs
└── wwwroot/          # index.html, style.css, app.js
```
