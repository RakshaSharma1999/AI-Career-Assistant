using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.DTOs
{
    public class AiImproveResponse
    {
        public string ImprovedText { get; set; } = string.Empty;
        public List<string> ChangesSummary { get; set; } = new();
    }
}
