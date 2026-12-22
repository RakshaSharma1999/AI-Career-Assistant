using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.DTOs
{
    public class AiJobResponse
    {
        public List<AiJobItem> Jobs { get; set; } = new();
    }
}
