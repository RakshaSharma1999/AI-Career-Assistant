using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.Entities
{
    public class ImprovedResume : Base
    {
        public int ResumeId { get; set; }

        [ForeignKey(nameof(ResumeId))]
        public Resume Resume { get; set; } = null!;

        public string ImprovedText { get; set; } = string.Empty;
        public string ChangesSummary { get; set; } = string.Empty;
    }
}
