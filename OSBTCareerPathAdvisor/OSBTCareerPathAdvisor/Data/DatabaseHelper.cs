using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using OSBTCareerPathAdvisor.Models;

namespace OSBTCareerPathAdvisor.Data
{
    public static class DatabaseHelper
    {
        private const string DatabaseFileName = "career_advisor.db";

        public static void InitializeDatabase()
        {
            string databasePath = GetDatabasePath();

            // Create the SQLite database file the first time the app needs it.
            if (!File.Exists(databasePath))
            {
                SQLiteConnection.CreateFile(databasePath);
            }

            // Open a connection and create the required tables if they do not exist yet.
            using (SQLiteConnection connection = new SQLiteConnection(GetConnectionString()))
            {
                connection.Open();

                string createStudentsTable = @"
                    CREATE TABLE IF NOT EXISTS Students (
                        StudentId INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Email TEXT,
                        StudyLevel TEXT NOT NULL,
                        CreatedAt TEXT NOT NULL
                    );";

                string createQuizResultsTable = @"
                    CREATE TABLE IF NOT EXISTS QuizResults (
                        ResultId INTEGER PRIMARY KEY AUTOINCREMENT,
                        StudentId INTEGER NOT NULL,
                        SelectedLevel TEXT NOT NULL,
                        RecommendedPath TEXT NOT NULL,
                        TopScore INTEGER NOT NULL,
                        ScoresJson TEXT NOT NULL,
                        CompletedAt TEXT NOT NULL,
                        FOREIGN KEY(StudentId) REFERENCES Students(StudentId)
                    );";

                using (SQLiteCommand command = new SQLiteCommand(createStudentsTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (SQLiteCommand command = new SQLiteCommand(createQuizResultsTable, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static int InsertStudent(Student student)
        {
            string sql = @"
                INSERT INTO Students (FullName, Email, StudyLevel, CreatedAt)
                VALUES (@FullName, @Email, @StudyLevel, @CreatedAt);
                SELECT last_insert_rowid();";

            using (SQLiteConnection connection = new SQLiteConnection(GetConnectionString()))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FullName", student.FullName);
                    command.Parameters.AddWithValue("@Email", student.Email);
                    command.Parameters.AddWithValue("@StudyLevel", student.StudyLevel);
                    command.Parameters.AddWithValue("@CreatedAt", student.CreatedAt.ToString("o"));

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public static void InsertQuizResult(QuizResult result)
        {
            string sql = @"
                INSERT INTO QuizResults
                    (StudentId, SelectedLevel, RecommendedPath, TopScore, ScoresJson, CompletedAt)
                VALUES
                    (@StudentId, @SelectedLevel, @RecommendedPath, @TopScore, @ScoresJson, @CompletedAt);";

            using (SQLiteConnection connection = new SQLiteConnection(GetConnectionString()))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", result.StudentId);
                    command.Parameters.AddWithValue("@SelectedLevel", result.SelectedLevel);
                    command.Parameters.AddWithValue("@RecommendedPath", result.RecommendedPath);
                    command.Parameters.AddWithValue("@TopScore", result.TopScore);
                    command.Parameters.AddWithValue("@ScoresJson", result.ScoresJson);
                    command.Parameters.AddWithValue("@CompletedAt", result.CompletedAt.ToString("o"));

                    command.ExecuteNonQuery();
                }
            }
        }

        public static DataTable GetQuizHistory()
        {
            string sql = @"
                SELECT
                    Students.FullName,
                    Students.Email,
                    Students.StudyLevel,
                    QuizResults.RecommendedPath,
                    QuizResults.TopScore,
                    QuizResults.CompletedAt
                FROM QuizResults
                INNER JOIN Students ON QuizResults.StudentId = Students.StudentId
                ORDER BY QuizResults.CompletedAt DESC;";

            using (SQLiteConnection connection = new SQLiteConnection(GetConnectionString()))
            {
                connection.Open();

                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, connection))
                {
                    DataTable historyTable = new DataTable();
                    adapter.Fill(historyTable);
                    return historyTable;
                }
            }
        }

        private static string GetDatabasePath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DatabaseFileName);
        }

        private static string GetConnectionString()
        {
            return "Data Source=" + GetDatabasePath() + ";Version=3;";
        }
    }
}
