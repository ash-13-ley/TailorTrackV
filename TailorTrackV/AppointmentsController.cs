using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TailorTrackV.Data;
using TailorTrackV.Models;
using static TailorTrackV.Models.Enums;

namespace TailorTrackV
{
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private void PopulateStatusDropdown(object? selectedStatus = null)
        {
            ViewBag.StatusList = new SelectList(
                Enum.GetValues(typeof(AppointmentStatus))
                    .Cast<AppointmentStatus>()
                    .Select(s => new
                    {
                        Value = s.ToString(),
                        Text = s.ToString()
                    }),
                "Value",
                "Text",
                selectedStatus
            );
        }

        private void PopulateClientProfilesDropdown(object? selectedClient = null)
        {
            ViewData["ClientProfileId"] = new SelectList(
                _context.ClientProfiles,
                "Id",
                "FullName",
                selectedClient
            );
        }

        // GET: Appointments
        public async Task<IActionResult> Index(
    string searchString,
    AppointmentStatus? statusFilter)
        {
            var user =
                await _userManager.GetUserAsync(User);

            var isTailor =
                User.IsInRole("Tailor");

            var appointments =
                _context.Appointments
                .Include(a => a.ClientProfile)
                .AsQueryable();

            // Clients only see their own appointments
            if (!isTailor)
            {
                appointments =
                    appointments.Where(a =>
                        a.ClientProfile.UserId == user.Id);
            }

            // Search
            if (!string.IsNullOrEmpty(searchString))
            {
                appointments = appointments.Where(a =>
                    a.ClientProfile.FullName
                        .Contains(searchString));
            }

            // Filter
            if (statusFilter.HasValue)
            {
                appointments = appointments.Where(a =>
                    a.Status == statusFilter.Value);
            }

            // Sort
            appointments =
                appointments.OrderBy(a =>
                    a.AppointmentDate);

            return View(
                await appointments.ToListAsync());
        }

        // Status Notification to Client
        [Authorize(Roles = "Tailor")]
        public async Task<IActionResult> Approve(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments
            .Include(a => a.ClientProfile)
            .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            appointment.Status =
                AppointmentStatus.Approved;

            _context.AuditTrails.Add(
            new AuditTrail
            {
            UserName = User.Identity!.Name!,
            Action = "Approved Appointment",
            EntityName = "Appointment",
            EntityId = appointment.Id,
            Timestamp = DateTime.Now
            });

            _context.Notifications.Add(
                new Notification
                {
                    UserId = appointment.ClientProfile.UserId,
                Message =
                "Your appointment has been approved.",
                CreatedAt = DateTime.Now
                });

            
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Tailor")]
        public async Task<IActionResult> Complete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments
            .Include(a => a.ClientProfile)
            .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            appointment.Status =
                AppointmentStatus.Completed;

            _context.Notifications.Add(
                new Notification
                {
                    UserId = appointment.ClientProfile.UserId,
                Message =
                "Your appointment is completed.",
                CreatedAt = DateTime.Now
                });

            _context.AuditTrails.Add(
                new AuditTrail
                {
                UserName = User.Identity.Name,
                Action = "Completed appointment",
                EntityName = "Appointment",
                EntityId = appointment.Id,
                Timestamp = DateTime.Now
                });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Appointments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments
                .Include(a => a.ClientProfile)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // GET: Appointments/Create
        public IActionResult Create()
        {
            PopulateClientProfilesDropdown();
            PopulateStatusDropdown();
            
            return View();
        }

        // POST: Appointments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ClientProfileId,AppointmentDate,ServiceType,Notes,Status,CreatedAt")] Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                PopulateStatusDropdown(appointment.Status);
                return View(appointment);
            }
            if (ModelState.IsValid)
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage);

                    return Content(string.Join(" | ", errors));
                }
                //Default "Pending" Status - Security Reasons
                appointment.Status = AppointmentStatus.Pending;

                _context.Add(appointment);

                var clientProfile =
                await _context.ClientProfiles
                .FirstOrDefaultAsync(c =>
                c.UserId == _userManager.GetUserId(User));

                var displayName =
                    clientProfile?.FullName
                    ?? User.Identity!.Name!;

                _context.AuditTrails.Add(new AuditTrail
                {
                    UserName = displayName,
                    Action = "Booked Appointment",
                    EntityName = "Appointment",
                    Timestamp = DateTime.Now
                });

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopulateClientProfilesDropdown(appointment.ClientProfileId);
            PopulateStatusDropdown(appointment.Status);
            return View(appointment);
        }

        // GET: Appointments/Edit/5
        [Authorize(Roles = "Tailor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }
            PopulateStatusDropdown();
            ViewData["ClientProfileId"] = new SelectList(_context.ClientProfiles, "Id", "FullName", appointment.ClientProfileId);
            return View(appointment);
        }

        // POST: Appointments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ClientProfileId,AppointmentDate,ServiceType,Notes,Status,CreatedAt")] Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                PopulateClientProfilesDropdown(appointment.ClientProfileId);
                PopulateStatusDropdown(appointment.Status);
                return View(appointment);
            }
            if (id != appointment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(appointment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AppointmentExists(appointment.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateClientProfilesDropdown(appointment.ClientProfileId);
            PopulateStatusDropdown(appointment.Status);
            return View(appointment);
        }

        // GET: Appointments/Delete/5
        [Authorize(Roles = "Tailor")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments
                .Include(a => a.ClientProfile)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // POST: Appointments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AppointmentExists(int id)
        {
            return _context.Appointments.Any(e => e.Id == id);
        }

        public async Task<IActionResult> Cancel(int id)
        {
            var appointment =
                await _context.Appointments
                .FindAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        //Post: Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(
    int id,
    string cancellationReason)
        {
            var appointment =
                await _context.Appointments
                .Include(a => a.ClientProfile)
                .FirstOrDefaultAsync(a =>
                    a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            appointment.Status =
                AppointmentStatus.Cancelled;
            appointment.CancellationReason =
                cancellationReason;
            var currentUserId =
            _userManager.GetUserId(User);

            var clientProfile =
                await _context.ClientProfiles
                    .FirstOrDefaultAsync(c =>
                        c.UserId == currentUserId);

            var currentUser =
                clientProfile?.FullName
                ?? User.Identity?.Name
                ?? "Unknown User";
            appointment.CancelledBy =
            currentUser;

            _context.AuditTrails.Add(
            new AuditTrail
            {
                UserName = currentUser,
                Action =
            $"Cancelled Appointment - {cancellationReason}",
            EntityName = "Appointment",
            EntityId = appointment.Id,
            Timestamp = DateTime.Now
            });

            if (User.IsInRole("Tailor"))
            {
                _context.Notifications.Add(
                    new Notification
                    {
                        UserId =
                            appointment.ClientProfile.UserId,

                        Message =
                            $"Your appointment was cancelled. Reason: {cancellationReason}",

                        CreatedAt =
                            DateTime.Now
                    });
            }



            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
