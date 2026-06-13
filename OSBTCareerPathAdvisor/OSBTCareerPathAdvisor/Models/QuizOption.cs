using System.Collections.Generic;

namespace OSBTCareerPathAdvisor.Models
{
    public class QuizOption
    {
        public char Letter { get; set; }
        public string Text { get; set; }
        public Dictionary<string, int> ScoreDeltas { get; set; }
    }
}
