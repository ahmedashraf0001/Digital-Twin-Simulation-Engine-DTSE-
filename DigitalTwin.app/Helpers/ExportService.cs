using ClosedXML.Excel;
using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Metadata;
using System.Reflection;

namespace DigitalTwin.Core.Helpers
{
    public class ExportService : IExportService
    {
        public byte[] GenerateExcel<T>(IEnumerable<T> data, string sheetName = "Report")
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // Header Styling
            for (int i = 0; i < props.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = props[i].Name;
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightBlue;
            }

            // Data Filling
            var rowData = data.ToList();
            for (int row = 0; row < rowData.Count; row++)
            {
                for (int col = 0; col < props.Length; col++)
                {
                    var value = props[col].GetValue(rowData[row]);

                    // معالجة الـ Complex Types
                    if (value != null && !value.GetType().IsPrimitive && value is not string)
                    {
                        value = "[Details In Sub-Sheet]"; // أو سيبه JSON لو حابب
                    }

                    worksheet.Cell(row + 2, col + 1).Value = value?.ToString() ?? string.Empty;
                }
            }

            worksheet.Columns().AdjustToContents(); // تظبيط عرض الأعمدة أوتوماتيكياً

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
