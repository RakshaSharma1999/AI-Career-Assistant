using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.DTOs
{
    public class AiAnalysisResponse
    {
        public string Summary { get; set; } = string.Empty;
        public List<string> Skills { get; set; } = new();
        public List<string> Suggestions { get; set; } = new();
    }
}
