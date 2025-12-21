using ClosedXML.Excel;
using DigitalTwin.Core.Interfaces;
using System.Reflection;

namespace DigitalTwin.Core.Helpers
{
    public class ExportService : IExportService
    {
        public byte[] GenerateExcel<T>(IEnumerable<T> data, string sheetName = "Report")
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);

            // الحصول على الخصائص التي لها Getter فقط
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                 .Where(p => p.CanRead)
                                 .ToArray();

            // 1. Header Styling
            for (int i = 0; i < props.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = props[i].Name;
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#D3D3D3"); // رمادي فاتح احترافي
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // 2. Data Filling
            var rowData = data.ToList();
            for (int row = 0; row < rowData.Count; row++)
            {
                for (int col = 0; col < props.Length; col++)
                {
                    var value = props[col].GetValue(rowData[row]);
                    var cell = worksheet.Cell(row + 2, col + 1);

                    if (value == null)
                    {
                        cell.Value = string.Empty;
                        continue;
                    }

                    // معالجة القيم بناءً على نوعها لضمان توافق ClosedXML
                    if (IsComplexType(value.GetType()))
                    {
                        cell.Value = "[Details In Sub-Sheet]";
                    }
                    else
                    {
                        // التعامل مع الأنواع الأساسية بشكل صحيح
                        if (value is DateTime dt) cell.Value = dt;
                        else if (value is bool b) cell.Value = b;
                        else if (value is double d) cell.Value = d;
                        else if (value is decimal dc) cell.Value = dc;
                        else if (value is int j) cell.Value = j;
                        else cell.Value = value.ToString(); // للـ strings و الـ Guids
                    }
                }
            }

            worksheet.Columns().AdjustToContents(); // تظبيط العرض

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        // دالة مساعدة لتحديد ما إذا كان النوع معقداً (List, Class, etc.)
        private bool IsComplexType(Type type)
        {
            if (type == typeof(string) || type == typeof(Guid) || type == typeof(DateTime) || type == typeof(decimal))
                return false;

            return type.IsClass || (type.IsInterface && !type.IsPrimitive);
        }
    }
}