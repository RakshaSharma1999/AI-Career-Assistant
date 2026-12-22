using CareerAssistant.Core.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;

namespace CareerAssistant.Infrastructure.Services;

public class PdfResumeTextExtractor : IResumeTextExtractor  
{
    public string ExtractText(Stream fileStream)
    {
        var text = new StringBuilder();

        using var document = PdfDocument.Open(fileStream);

        foreach (var page in document.GetPages())
        {
            text.AppendLine(page.Text);
        }

        return text.ToString();
    }

}
