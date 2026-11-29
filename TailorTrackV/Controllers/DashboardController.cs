using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TailorTrackV.Data;
using static TailorTrackV.Models.Enums;

namespace TailorTrackV.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public DashboardController(
            ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user =
                await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var isTailor =
                User.IsInRole("Tailor");

            if (isTailor)
            {
                ViewBag.TotalClients =
                    _context.ClientProfiles.Count();

                ViewBag.TotalAppointments =
                    _context.Appointments.Count();

                ViewBag.TotalOrders =
                    _context.TailoringOrders.Count();

                ViewBag.CompletedOrders =
                    _context.TailoringOrders
                        .Count(o =>
                            o.Status ==
                            Models.Enums.OrderStatus.Finished);

                ViewBag.RecentActivities =
                _context.AuditTrails
                .OrderByDescending(a => a.Timestamp)
                .Take(10)
                .ToList();

                return View("TailorDashboard");
            }

            var clientProfile =
                await _context.ClientProfiles
                .FirstOrDefaultAsync(c =>
                    c.UserId == user.Id);

            if (clientProfile == null)
            {
                return RedirectToAction(
                    "Create",
                    "ClientProfiles");
            }

            ViewBag.MyAppointments =
                _context.Appointments
                    .Count(a =>
                        a.ClientProfileId ==
                        clientProfile.Id);

            ViewBag.MyOrderCount =
                _context.TailoringOrders
                    .Count(o =>
                        o.ClientProfileId ==
                        clientProfile.Id);

            ViewBag.MyMeasurements =
                _context.MeasurementCards
                    .Count(m =>
                        m.ClientProfileId ==
                        clientProfile.Id);

            

            ViewBag.ActiveOrders =
    await _context.TailoringOrders
        .Include(o => o.ClientProfile)
        .Where(o =>
            o.ClientProfileId == clientProfile.Id &&
            o.Status != OrderStatus.Finished)
        .CountAsync();

            ViewBag.CompletedOrders =
    await _context.TailoringOrders
        .Include(o => o.ClientProfile)
        .Where(o =>
            o.ClientProfileId == clientProfile.Id &&
            o.Status == OrderStatus.Finished)
        .CountAsync();

            ViewBag.RecentOrders =
    await _context.TailoringOrders
        .Where(o =>
            o.ClientProfileId == clientProfile.Id)
        .OrderByDescending(o => o.CreatedAt)
        .Take(5)
        .ToListAsync();

            return View("ClientDashboard");
        }
    }
}
