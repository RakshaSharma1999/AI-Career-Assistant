using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.DTOs
{
    public class JobRecommendationDto
    {
        public int Id { get; set; }
        public int ResumeId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public int MatchScore { get; set; }
        public List<string> SkillsToAdd { get; set; } = new();
        public string SearchKeywords { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
