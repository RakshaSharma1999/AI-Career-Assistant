using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.DTOs
{
    public class ImprovedResumeDto
    {
        public int Id { get; set; }
        public int ResumeId { get; set; }
        public string ImprovedText { get; set; } = string.Empty;
        public List<string> ChangesSummary { get; set; } = new();
        public DateTime CreatedAt { get; set; }

    }
}
