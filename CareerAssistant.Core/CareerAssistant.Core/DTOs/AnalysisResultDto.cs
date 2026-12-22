using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.DTOs
{
    public class AnalysisResultDto
    {
        public int Id { get; set; }
        public int ResumeId { get; set; }
        public string Summary { get; set; } = string.Empty;
        public List<string> Skills { get; set; } = new();
        public List<string> Suggestions { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
}
