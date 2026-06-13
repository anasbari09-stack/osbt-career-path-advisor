using System;

namespace OSBTCareerPathAdvisor.Models
{
    public class QuizResult
    {
        public int ResultId { get; set; }
        public int StudentId { get; set; }
        public string SelectedLevel { get; set; }
        public string RecommendedPath { get; set; }
        public int TopScore { get; set; }
        public string ScoresJson { get; set; }
        public DateTime CompletedAt { get; set; }
    }
}
