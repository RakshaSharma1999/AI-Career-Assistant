using CareerAssistant.Core.IServices;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Infrastructure.Services
{
    public class PdfGenerator : IPdfGenerator
    {
        public byte[] GenerateResumePdf(string title, string text)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .Text(title)
                        .SemiBold().FontSize(18);

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        column.Spacing(4);

                        foreach (var line in text.Split('\n'))
                        {
                            column.Item().Text(line.TrimEnd());
                        }
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                        });
                });
            });

            return document.GeneratePdf();
        }
    }
}
