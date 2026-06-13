# Decisions

## 1. Framework
Decision:
Use .NET Framework 4.8 with Windows Forms.

Reason:
It is stable for desktop apps and works well with Visual Studio Designer.

## 2. Database
Decision:
Use SQLite.

Reason:
SQLite is fast, local, simple, and easier to deliver than SQL Server for a desktop school project.

## 3. Questions storage
Decision:
Store quiz questions in code using QuizData.cs.

Reason:
Questions are fixed in the MVP. Storing them in SQLite would add unnecessary tables and complexity.

## 4. Database methods
Decision:
Only add InsertStudent, InsertQuizResult, and GetQuizHistory for MVP.

Reason:
The app is not a full CRUD system. The core flow is student → quiz → result → history.

## UI Language

Decision:
The desktop app UI will use French.

Reason:
The application is intended for OSBT students and orientation staff, and French is more suitable for the school context and francophone students.

Portfolio note:
The GitHub README and presentation can remain in English to make the project more attractive internationally.