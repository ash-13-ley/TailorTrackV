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
    public class TailoringOrdersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        private readonly ApplicationDbContext _context;

        public TailoringOrdersController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private void PopulateStatusDropdown(object? selectedStatus = null)
        {
            ViewBag.StatusList = new SelectList(
                Enum.GetValues(typeof(OrderStatus))
                    .Cast<OrderStatus>()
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

        [Authorize(Roles = "Tailor")]
        public async Task<IActionResult> UpdateStatus(int? id,
        OrderStatus status)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.TailoringOrders
            .Include(o => o.ClientProfile)
            .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            order.Status = status;

            _context.AuditTrails.Add(
            new AuditTrail
            {
            UserName = User.Identity!.Name!,
            Action = $"Changed Order Status to {status}",
            EntityName = "Tailoring Order",
            EntityId = order.Id,
            Timestamp = DateTime.Now
            });

            string message = "";

            switch (status)
            {
                case OrderStatus.Cutting:
                    message = "Your order is now being cut.";
                    break;

                case OrderStatus.Sewing:
                    message = "Your order is currently being sewn.";
                    break;

                case OrderStatus.Finished:
                    message = "Your order is completed and ready for pickup.";
                    break;
            }
            if (!string.IsNullOrEmpty(order.ClientProfile?.UserId))
            {
                _context.Notifications.Add(
                    new Notification
                    {
                        UserId = order.ClientProfile.UserId,
                        Message = message,
                        CreatedAt = DateTime.Now
                    });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: TailoringOrders
        public async Task<IActionResult> Index()
        {
            var user =
                await _userManager.GetUserAsync(User);

            var isTailor =
                User.IsInRole("Tailor");

            var orders =
                _context.TailoringOrders
                .Include(o => o.ClientProfile)
                .AsQueryable();

            if (!isTailor)
            {
                orders =
                    orders.Where(o =>
                        o.ClientProfile.UserId == user.Id);
            }

            return View(
                await orders.ToListAsync());
        }

        // GET: TailoringOrders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tailoringOrder = await _context.TailoringOrders
                .Include(t => t.ClientProfile)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tailoringOrder == null)
            {
                return NotFound();
            }

            return View(tailoringOrder);
        }

        // GET: TailoringOrders/Create
        [Authorize(Roles = "Tailor")]
        public IActionResult Create()
        {
            PopulateClientProfilesDropdown();
            PopulateStatusDropdown();

            return View();
        }

        // POST: TailoringOrders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ClientProfileId,ClothingType,Price,Status,Remarks,DueDate,CreatedAt")] TailoringOrder tailoringOrder)
        {

            if (!ModelState.IsValid)
            {
                PopulateClientProfilesDropdown(tailoringOrder.ClientProfileId);
                PopulateStatusDropdown(tailoringOrder.Status);
                return View(tailoringOrder);
            }

            if (ModelState.IsValid)
            {
                _context.Add(tailoringOrder);
                await _context.SaveChangesAsync();
                return RedirectToAction(
            "Create",
            "MeasurementCards",
            new
            {
                clientProfileId = tailoringOrder.ClientProfileId,
                clothingType = tailoringOrder.ClothingType
            });
            }

            return View(tailoringOrder);
        }



        // GET: TailoringOrders/Edit/5
        [Authorize(Roles = "Tailor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tailoringOrder = await _context.TailoringOrders.FindAsync(id);
            if (tailoringOrder == null)
            {
                return NotFound();
            }
            PopulateClientProfilesDropdown(tailoringOrder.ClientProfileId);
            PopulateStatusDropdown(tailoringOrder.Status);
            return View(tailoringOrder);
        }

        // POST: TailoringOrders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ClientProfileId,ClothingType,Price,Status,Remarks,DueDate,CreatedAt")] TailoringOrder tailoringOrder)
        {
            if (!ModelState.IsValid)
            {
                PopulateClientProfilesDropdown(tailoringOrder.ClientProfileId);
                PopulateStatusDropdown(tailoringOrder.Status);
                return View(tailoringOrder);
            }

            if (id != tailoringOrder.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tailoringOrder);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TailoringOrderExists(tailoringOrder.Id))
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
            PopulateClientProfilesDropdown(tailoringOrder.ClientProfileId);
            PopulateStatusDropdown(tailoringOrder.Status);
            return View(tailoringOrder);
           
        }

        // GET: TailoringOrders/Delete/5
        [Authorize(Roles = "Tailor")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tailoringOrder = await _context.TailoringOrders
                .Include(t => t.ClientProfile)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tailoringOrder == null)
            {
                return NotFound();
            }

            return View(tailoringOrder);
        }

        // POST: TailoringOrders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tailoringOrder = await _context.TailoringOrders.FindAsync(id);
            if (tailoringOrder != null)
            {
                _context.TailoringOrders.Remove(tailoringOrder);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TailoringOrderExists(int id)
        {
            return _context.TailoringOrders.Any(e => e.Id == id);
        }
    }
}
