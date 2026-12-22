using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.IServices
{
    public interface IPdfGenerator
    {
        byte[] GenerateResumePdf(string title, string text);
    }
}
