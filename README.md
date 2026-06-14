# OSBT Career Path Advisor

## Project Overview

OSBT Career Path Advisor is a C# Windows Forms desktop application that helps students choose a suitable OSBT study path using a short orientation quiz.

The application uses a rule-based scoring system, not an AI API. Students answer behavior-based questions, the app calculates category scores, recommends a program based on the selected study level, and saves the result locally in SQLite.

The desktop UI is in French because the app is intended for OSBT students and francophone/African students. The documentation and presentation are in English for portfolio purposes.

## Problem Solved

New students may feel unsure when choosing between study paths such as software development, data, networks, marketing, design, business, finance, logistics, or human resources.

This app gives students a simple guided experience that turns their interests and preferences into a clear study recommendation.

## Target Users

- New OSBT students
- Orientation staff
- School advisors
- Students comparing different study paths

## Main Features

- French welcome screen
- Student information form
- Study level selection
- One-question-at-a-time orientation quiz
- Rule-based scoring system
- Level-based program recommendation
- Result screen
- Local SQLite saving
- Simple history screen for previous results

## Tech Stack

- C#
- Windows Forms
- .NET Framework 4.8
- SQLite
- System.Data.SQLite.Core
- Visual Studio / VS Code

## App Flow

1. The user starts on `MainForm`.
2. The user clicks `Commencer`.
3. `StudentInfoForm` collects full name, optional email, and study level.
4. `QuizForm` shows 8 behavior-based questions.
5. The app calculates scores using fixed category rules.
6. The app recommends a study program using the selected study level and highest scoring category.
7. The result is saved to SQLite.
8. `ResultForm` displays the recommendation.
9. `HistoryForm` shows previous saved results.

## Database Design

The app uses SQLite as a local database.

SQLite stores only students and quiz results. Quiz questions are stored in code, not in the database, because they are fixed for the MVP.

### Students Table

- `StudentId`
- `FullName`
- `Email`
- `StudyLevel`
- `CreatedAt`

### QuizResults Table

- `ResultId`
- `StudentId`
- `SelectedLevel`
- `RecommendedPath`
- `TopScore`
- `ScoresJson`
- `CompletedAt`

## Screens / Forms

- `MainForm`: welcome/dashboard screen
- `StudentInfoForm`: collects student information before the quiz
- `QuizForm`: shows one quiz question at a time
- `ResultForm`: displays the recommended program and top score
- `HistoryForm`: displays saved quiz results from SQLite

## How to Run the Project

1. Open the solution in Visual Studio.
2. Restore NuGet packages if needed.
3. Build the project.
4. Run the Windows Forms application.
5. Start a new quiz from the main screen.

The SQLite database file is created automatically when the app runs.

## What I Learned

- How to structure a C# Windows Forms project
- How to create multiple forms and navigate between them
- How to build a rule-based scoring system
- How to store fixed quiz questions in code
- How to use SQLite in a desktop application
- How to save and display history from a local database
- How to keep the UI simple and focused for an MVP

## Future Improvements

- Add a more polished visual theme
- Add charts for score distribution
- Add PDF report export
- Add search or filtering in history
- Add an admin mode for managing programs
- Add more detailed explanations for each recommendation
- Add optional multilingual support
