namespace DigitalTwin.Core.Interfaces
{
    public interface IExportService
    {
        byte[] GenerateExcel<T>(IEnumerable<T> data, string sheetName = "Report");
    }
}