# OSBT Career Path Advisor

## Project idea
A C# desktop application that helps students choose a suitable study/career path using a guided quiz and scoring system.

## Problem
New students may feel confused when choosing between programs such as software development, data, marketing, business, commerce, design, or networks.

## Solution
The app collects student information, asks orientation questions, calculates scores, recommends a path, and saves the result in a local SQLite database.

## Target users
- New students
- Orientation staff
- School advisors

## MVP features
- Student information form
- Orientation quiz
- Scoring system
- Recommendation result
- Save result in SQLite
- View previous results/history

## Later features
- Export PDF report
- Charts
- Admin login
- Advanced UI theme
- Connect with web app API

## Tech stack
- C#
- Windows Forms
- SQLite
- Visual Studio / VS Code
- Codex or GitHub Copilot as coding assistant

## Database decision - draft

Storage:
SQLite local database

Main tables:
- Students
- QuizResults

Reason:
SQLite is lightweight, fast for desktop apps, and easier to deliver than SQL Server for a school project.

## Final database schema

Database:
SQLite

### Students table
- StudentId: integer primary key autoincrement
- FullName: text required
- Email: text optional
- CreatedAt: text required

### QuizResults table
- ResultId: integer primary key autoincrement
- StudentId: integer required, foreign key to Students
- RecommendedPath: text required
- TopScore: integer required
- ScoresJson: text required
- CompletedAt: text required

### Database decision
For the MVP, I will use only two tables: Students and QuizResults.  
This keeps the app simple and fast to build, while still allowing one student to have multiple quiz results over time.

I will not store every quiz answer in the MVP.  
I will store the final recommendation and category scores as JSON.

## Final screens decision

### 1. MainForm
Purpose:
Welcome/dashboard screen.

Contains:
- App title
- Short description
- Start New Quiz button
- View History button
- Optional small last result preview later

Decision:
This is not a complex dashboard. It is a simple entry screen.

### 2. StudentInfoForm
Purpose:
Collect basic student information before the quiz.

Fields:
- Full name
- Email

Validation:
- Full name is required
- Email is optional but must be valid if entered

### 3. QuizForm
Purpose:
Show orientation questions and collect answers.

Decision:
Use one QuizForm that shows one question at a time with Next/Previous buttons.
This gives better UX without creating many forms.

### 4. ResultForm
Purpose:
Show the recommendation result.

Shows:
- Recommended path
- Top score
- Short explanation
- Save result confirmation

### 5. HistoryForm
Purpose:
Show previous quiz results saved in SQLite.

Shows:
- Student name
- Recommended path
- Completed date

Decision:
History is included in MVP, but simple. No login, no charts, no advanced search now.

## Quiz decision

Number of questions:
8 questions

Reason:
8 questions is balanced. It gives better recommendation quality than 5 questions, but it is still fast to build and easy for users to complete.

Quiz UX:
The app will use one QuizForm and show one question at a time using currentQuestionIndex.

## Level-based recommendation decision

The app will ask the student to choose a study level before the quiz:
- Technicien Spécialisé
- Licence Pro
- Master

The app will use the same 8 quiz questions for all levels.

After calculating category scores, the app will recommend a real OSBT program based on:
1. The highest scoring category
2. The selected study level

Reason:
This makes the app more useful and attractive for presentation without creating separate quizzes for each level.

## Updated database schema

### Students table
- StudentId: integer primary key autoincrement
- FullName: text required
- Email: text optional
- StudyLevel: text required
- CreatedAt: text required

### QuizResults table
- ResultId: integer primary key autoincrement
- StudentId: integer required, foreign key to Students
- SelectedLevel: text required
- RecommendedPath: text required
- TopScore: integer required
- ScoresJson: text required
- CompletedAt: text required

## Scoring categories
- Software
- Networks
- Data
- Marketing
- Design
- Business
- Finance
- CommerceLogistics
- HR

## Recommendation logic
The app calculates scores from quiz answers, finds the highest scoring category, then maps that category to a real OSBT program according to the selected study level.

## Tie handling decision

For the MVP, if two or more categories have the same highest score, the app will choose the first highest category based on a fixed category priority order.

Reason:
The MVP should give one clear recommendation to avoid confusing the user.

Future improvement:
Show a secondary recommendation when two categories have close scores.

## Final quiz questions decision

The quiz will have 8 behavior-based questions.

The first draft was not balanced enough because Software and Business appeared too often, while Networks, Finance, and HR were weak.

I updated Q5 and Q7 to improve fairness and give Networks, Finance, and HR more chances to score points.

Questions will be stored in code using a QuizData class, not in the database.

Reason:
The questions are fixed for MVP, so storing them in the database would add unnecessary complexity.

Q1 — Problem-solving style
What type of problem do you enjoy solving most?

A) Technical and logical problems → Software +2
B) Numbers, data, and patterns → Data +2
C) Business organization problems → Business +2
D) People and team problems → HR +2
Q2 — Preferred school project role
Which role would you choose in a school project?

A) Build an app or website → Software +2
B) Design posters, visuals, or interfaces → Design +2
C) Present and promote the project → Marketing +2
D) Manage tasks and team planning → Business +2
Q3 — Work environment
Where do you see yourself working?

A) Tech company or software team → Software +2
B) Cybersecurity or IT infrastructure team → Networks +2
C) Marketing or communication agency → Marketing +2
D) Logistics, import/export, or operations → CommerceLogistics +2
Q4 — Numbers and operations
Which task feels more interesting?

A) Analyze numbers to make decisions → Data +2
B) Manage budgets and accounting → Finance +2
C) Study customer behavior and market needs → Marketing +1, Business +1
D) Organize transport or international trade → CommerceLogistics +2
Q5 — Department preference
Which department would you like to work in?

A) Finance and accounting → Finance +2
B) HR and recruitment → HR +2
C) IT operations and networks → Networks +2
D) Sales, clients, and communication → Marketing +1, CommerceLogistics +1
Q6 — Technical interest
Which technical area attracts you most?

A) Web and mobile applications → Software +2
B) Networks, systems, and security → Networks +2
C) Data dashboards and analysis → Data +2
D) Digital multimedia creation → Design +1, Marketing +1
Q7 — Daily work preference
What kind of daily work do you prefer?

A) Creating visual designs and digital content → Design +2
B) Managing people and solving workplace issues → HR +2
C) Working with invoices, reports, and financial control → Finance +2
D) Planning business growth and team strategy → Business +2
Q8 — Long-term career direction
Which future sounds most interesting?

A) Developer or software engineer → Software +2
B) Data analyst or digital analyst → Data +2
C) Manager, entrepreneur, or business leader → Business +2
D) International trade, logistics, or business operations → CommerceLogistics +2

## Framework decision

The project uses .NET Framework 4.8 with Windows Forms.

Reason:
.NET Framework 4.8 is stable for Windows desktop applications and works well with Visual Studio Windows Forms Designer.