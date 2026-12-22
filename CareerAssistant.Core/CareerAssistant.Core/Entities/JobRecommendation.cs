using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.Entities
{
    public class JobRecommendation : Base
    {
        public int ResumeId { get; set; }

        [ForeignKey(nameof(ResumeId))]
        public Resume Resume { get; set; } = null!;

        public string JobTitle { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public int MatchScore { get; set; }
        public string SkillsToAdd { get; set; } = string.Empty;
        public string SearchKeywords { get; set; } = string.Empty;

    }
}
