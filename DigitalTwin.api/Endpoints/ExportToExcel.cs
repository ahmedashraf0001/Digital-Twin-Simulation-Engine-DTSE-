using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Metadata;
using FastEndpoints;

namespace DigitalTwin.Web.Endpoints
{
    public class ExportToExcel : Endpoint<ExportToExcel.Request, byte[]>
    {
        public class Request
        {
            public Guid RunId { get; set; }
        }

        ISimulationController Controller;

        public ExportToExcel(ISimulationController Controller)
        {
            this.Controller = Controller;
        }

        public override void Configure()
        {
            Get("/process/runs/{RunId}/export");
            AllowAnonymous();
        }

        public override async System.Threading.Tasks.Task HandleAsync(Request req, System.Threading.CancellationToken ct)
        {
            var bytes = await Controller.ExportRunToExcelAsync(req.RunId);

            if (bytes == null || bytes.Length == 0)
            {
                await Send.NotFoundAsync(ct);
                return;
            }

            string fileName = $"Simulation_{req.RunId}.xlsx";

            // إضافة الهيدر المسؤول عن اسم الملف والتحميل
            HttpContext.Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{fileName}\"");

            // إرسال المصفوفة مباشرة
            await Send.BytesAsync(bytes,
                contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                cancellation: ct);
        }
    }
}
