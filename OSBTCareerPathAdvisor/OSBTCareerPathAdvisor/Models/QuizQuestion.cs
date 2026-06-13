using System.Collections.Generic;

namespace OSBTCareerPathAdvisor.Models
{
    public class QuizQuestion
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public List<QuizOption> Options { get; set; }
    }
}
