namespace DigitalTwin.Core.Interfaces
{
    public interface IExportHelper
    {
        byte[] GenerateExcel<T>(IEnumerable<T> data, string sheetName = "Report");
    }
}