using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.Entities
{
    public class Resume : Base
    {
        public string FileName { get; set; } = string.Empty;
        public string ExtractedText { get; set; } = string.Empty;
        public List<AnalysisResult> AnalysisResults { get; set; } = new();
        public List<ImprovedResume> ImprovedResumes { get; set; } = new();
        public List<JobRecommendation> JobRecommendations { get; set; } = new();
    }
}
