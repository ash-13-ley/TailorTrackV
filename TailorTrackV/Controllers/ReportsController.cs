using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using TailorTrackV.Data;

namespace TailorTrackV.Controllers
{
    [Authorize(Roles = "Tailor")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalClients =
                _context.ClientProfiles.Count();

            ViewBag.TotalAppointments =
                _context.Appointments.Count();

            ViewBag.PendingAppointments =
                _context.Appointments.Count(a =>
                    a.Status ==
                    Models.Enums.AppointmentStatus.Pending);

            ViewBag.CompletedOrders =
                _context.TailoringOrders.Count(o =>
                    o.Status ==
                    Models.Enums.OrderStatus.Finished);

            return View();
        }

        public IActionResult ExportAppointmentsCsv()
        {
            var appointments =
                _context.Appointments.ToList();

            var builder = new StringBuilder();

            builder.AppendLine(
                "Id,ServiceType,Status,AppointmentDate");

            foreach (var item in appointments)
            {
                builder.AppendLine(
                    $"{item.Id}," +
                    $"{item.ServiceType}," +
                    $"{item.Status}," +
                    $"{item.AppointmentDate}");
            }

            return File(
                Encoding.UTF8.GetBytes(builder.ToString()),
                "text/csv",
                "AppointmentsReport.csv");
        }
    }
}