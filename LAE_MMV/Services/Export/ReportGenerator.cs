using iTextSharp.text;
using iTextSharp.text.pdf;
using LAE_MMV.Models;
using System.IO;
using System.Reflection.Metadata;
using System.Windows.Documents;

namespace LAE_MMV.Services.Export
{
    public class ReportGenerator : IReportGenerator
    {
        public void GenerateReport(MineModel model,
                                IEnumerable<CalculationResult> results,
                                string filePath)
        {
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                var doc = new Document();
                var writer = PdfWriter.GetInstance(doc, stream);

                doc.Open();

                // Заголовок
                doc.Add(new Paragraph($"Отчет по модели шахты: {model.MineName}")
                {
                    Alignment = Element.ALIGN_CENTER,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18)
                });

                // Таблица результатов
                var table = new PdfPTable(4)
                {
                    WidthPercentage = 100
                };

                table.AddCell("Выработка");
                table.AddCell("Расход воздуха");
                table.AddCell("Потери давления");
                table.AddCell("Устойчивость");

                foreach (var result in results)
                {
                    table.AddCell(result.ShaftName);
                    table.AddCell($"{result.Airflow:F2} м³/с");
                    table.AddCell($"{result.PressureLoss:F2} Па");
                    table.AddCell($"{result.FireStabilityFactor:P0}");
                }

                doc.Add(table);
                doc.Close();
            }
        }
    }
}