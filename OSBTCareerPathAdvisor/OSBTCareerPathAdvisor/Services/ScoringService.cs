using System.Collections.Generic;
using System.Linq;
using System.Text;
using OSBTCareerPathAdvisor.Models;

namespace OSBTCareerPathAdvisor.Services
{
    public static class ScoringService
    {
        private static readonly string[] CategoryPriority =
        {
            "Software",
            "Data",
            "Networks",
            "Marketing",
            "Design",
            "Business",
            "Finance",
            "CommerceLogistics",
            "HR"
        };

        public static Dictionary<string, int> CreateEmptyScores()
        {
            Dictionary<string, int> scores = new Dictionary<string, int>();

            foreach (string category in CategoryPriority)
            {
                scores.Add(category, 0);
            }

            return scores;
        }

        public static void ApplyScores(Dictionary<string, int> scores, QuizOption option)
        {
            // Add the selected option's points to the running category scores.
            foreach (KeyValuePair<string, int> scoreDelta in option.ScoreDeltas)
            {
                if (!scores.ContainsKey(scoreDelta.Key))
                {
                    scores.Add(scoreDelta.Key, 0);
                }

                scores[scoreDelta.Key] += scoreDelta.Value;
            }
        }

        public static string GetTopCategory(Dictionary<string, int> scores)
        {
            int topScore = GetTopScore(scores);

            // In a tie, the first category in CategoryPriority wins.
            foreach (string category in CategoryPriority)
            {
                if (scores.ContainsKey(category) && scores[category] == topScore)
                {
                    return category;
                }
            }

            return "Software";
        }

        public static int GetTopScore(Dictionary<string, int> scores)
        {
            if (scores.Count == 0)
            {
                return 0;
            }

            return scores.Values.Max();
        }

        public static string SerializeScores(Dictionary<string, int> scores)
        {
            // Create a simple JSON object without adding another package.
            StringBuilder json = new StringBuilder();
            json.Append("{");

            for (int i = 0; i < CategoryPriority.Length; i++)
            {
                string category = CategoryPriority[i];
                int score = scores.ContainsKey(category) ? scores[category] : 0;

                json.Append("\"");
                json.Append(category);
                json.Append("\":");
                json.Append(score);

                if (i < CategoryPriority.Length - 1)
                {
                    json.Append(",");
                }
            }

            json.Append("}");
            return json.ToString();
        }
    }
}
