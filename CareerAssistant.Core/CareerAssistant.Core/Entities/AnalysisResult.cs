using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.Entities
{
    public class AnalysisResult :Base
    {
        public int ResumeId { get; set; }
        [ForeignKey("ResumeId")]
        public Resume Resume { get; set; } = null!;
        public string Summary { get; set; } = string.Empty;
        public string Skills { get; set; } = string.Empty;
        public string Suggestions { get; set; } = string.Empty;
      
    }
}
