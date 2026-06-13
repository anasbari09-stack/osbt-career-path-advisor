# AI Context - OSBT Career Path Advisor

## Project
C# Windows Forms desktop app for OSBT career orientation.

## Framework
.NET Framework 4.8

## Database
SQLite using System.Data.SQLite.Core

## Current status
- Project structure created
- Models created
- DatabaseHelper created
- SQLite package installed
- Insert/select methods added
- Build passes

## MVP
- Student info form
- One-question-at-a-time quiz
- Rule-based scoring
- Level-based recommendation
- Save result in SQLite
- Simple history page

## Important decisions
- No login now
- No charts now
- No PDF export now
- No questions table in database
- Questions stored in QuizData.cs
- SQLite stores only Students and QuizResults

## Current next step
Create QuizData and scoring/recommendation services.

## Rules for AI
- Do not build the full app at once
- Do not redesign UI unless asked
- Do not add extra features
- Keep code beginner-friendly
- Explain changes shortly
- Build after every step