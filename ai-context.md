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
- Quiz data and scoring/recommendation services created
- Step 1.7 completed: MainForm welcome/dashboard UI designed
- MainForm UI language changed to French
- Step 1.8 completed: StudentInfoForm created
- Step 1.9 completed: QuizForm created and connected to StudentInfoForm
- Step 1.9b completed: QuizForm polished and ResultForm created
- Quiz translated to French
- Previous scoring bug fixed by recalculating scores from saved answers
- Step 1.10 completed: student and quiz result saving added
- Step 1.11 completed: HistoryForm created and connected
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

## Step 1.7 update
Files changed:
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/MainForm.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/MainForm.Designer.cs
- ai-context.md

Build status:
- Passed with 0 warnings and 0 errors

## MainForm language update
- MainForm UI text changed to French for OSBT and francophone/African students
- Build passed with 0 warnings and 0 errors

## Step 1.8 update
Files created/changed:
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/StudentInfoForm.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/StudentInfoForm.Designer.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/StudentInfoForm.resx
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/MainForm.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/OSBTCareerPathAdvisor.csproj
- ai-context.md

Build status:
- Passed with 0 warnings and 0 errors

## Step 1.9 update
Files created/changed:
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/QuizForm.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/QuizForm.Designer.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/QuizForm.resx
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/StudentInfoForm.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/OSBTCareerPathAdvisor.csproj
- ai-context.md

Build status:
- Passed with 0 warnings and 0 errors

## Step 1.9b update
- Quiz translated to French
- ResultForm created
- Previous scoring bug fixed

Files created/changed:
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/Services/QuizData.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/Services/RecommendationService.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/QuizForm.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/ResultForm.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/ResultForm.Designer.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/ResultForm.resx
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/StudentInfoForm.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/OSBTCareerPathAdvisor.csproj
- ai-context.md

Build status:
- Passed with 0 warnings and 0 errors

## Step 1.10 update
- Student/result saving added

Files changed:
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/QuizForm.cs
- ai-context.md

Build status:
- Passed with 0 warnings and 0 errors

## Step 1.11 update
- HistoryForm created
- MainForm history button connected

Files created/changed:
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/HistoryForm.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/HistoryForm.Designer.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/HistoryForm.resx
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/MainForm.cs
- OSBTCareerPathAdvisor/OSBTCareerPathAdvisor/OSBTCareerPathAdvisor.csproj
- ai-context.md

Build status:
- Passed with 0 warnings and 0 errors

## Current next step
Step 1.12 Final MVP test and polish

## Rules for AI
- Do not build the full app at once
- Do not redesign UI unless asked
- Do not add extra features
- Keep code beginner-friendly
- Explain changes shortly
- Build after every step
