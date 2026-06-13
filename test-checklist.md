# MVP Manual Test Checklist

## Startup Test
- Launch the application.
- Confirm `MainForm` opens without errors.
- Confirm the French welcome screen shows the start and history buttons.

## Student Validation Test
- Click `Commencer`.
- Try continuing with an empty full name and confirm validation appears.
- Enter an invalid email without `@` or `.` and confirm validation appears.
- Try continuing without selecting a study level and confirm validation appears.
- Enter a valid full name, optional valid email, and select a study level.

## Quiz Navigation Test
- Confirm `QuizForm` opens after valid student information.
- Confirm questions are shown one at a time in French.
- Try clicking `Suivant` without selecting an answer and confirm validation appears.
- Select answers and move forward.
- Use `Précédent` and confirm the previous selected answer is restored.
- Confirm `Précédent` is disabled on the first question.
- Confirm the last button changes to `Voir le résultat`.

## Result Display Test
- Complete all 8 questions.
- Confirm `ResultForm` opens.
- Confirm it shows the student name, study level, recommended program, main category, and top score.
- Click `Retour à l’accueil` and confirm the app returns to the main screen.

## SQLite Save Test
- Complete one full quiz.
- Confirm no save error message appears.
- Confirm `career_advisor.db` is created in the application output folder.
- Confirm the result is saved after clicking `Voir le résultat`.

## History Persistence Test
- From `MainForm`, click `Voir l’historique`.
- Confirm `HistoryForm` opens and loads saved results.
- Confirm the grid is read-only and uses French column headers.
- Click `Actualiser` and confirm the data reloads.
- Close and reopen the app, then confirm the previous result still appears in history.
