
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

namespace TailorTrackV
{
    public class MeasurementCardsController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public MeasurementCardsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: MeasurementCards
        public async Task<IActionResult> Index()
        {
            var user =
                await _userManager.GetUserAsync(User);

            var isTailor =
                User.IsInRole("Tailor");

            var cards =
                _context.MeasurementCards
                .Include(m => m.ClientProfile)
                .AsQueryable();

            if (!isTailor)
            {
                cards =
                    cards.Where(m =>
                        m.ClientProfile.UserId == user.Id);
            }


            return View(
                await cards.ToListAsync());
        }

        // GET: MeasurementCards/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var measurementCard = await _context.MeasurementCards
                .Include(m => m.ClientProfile)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (measurementCard == null)
            {
                return NotFound();
            }

            return View(measurementCard);
        }

        // GET: MeasurementCards/Create
        [Authorize(Roles = "Tailor")]
        public IActionResult Create(int? clientProfileId, string? clothingType)
        {
            var measurementCard = new MeasurementCard();

            if (clientProfileId.HasValue)
            {
                measurementCard.ClientProfileId = clientProfileId.Value;
            }

            ViewData["ClientProfileId"] =
                new SelectList(
                    _context.ClientProfiles,
                    "Id",
                    "FullName",
                    clientProfileId);

            return View(measurementCard);
        }

        // POST: MeasurementCards/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MeasurementCard measurementCard)
        {
            if (!ModelState.IsValid)
            {
                return View(measurementCard);
            }

            try
            {
                _context.Add(measurementCard);

                _context.AuditTrails.Add(
                new AuditTrail
                {
                    UserName = User.Identity!.Name!,
                    Action = "Recorded Measurements",
                    EntityName = "Measurement Card",
                    EntityId = measurementCard.Id,
                    Timestamp = DateTime.Now
                });

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Measurements saved successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);

                return View(measurementCard);
            }
        }

        // GET: MeasurementCards/Edit/5
        [Authorize(Roles = "Tailor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var measurementCard = await _context.MeasurementCards.FindAsync(id);
            if (measurementCard == null)
            {
                return NotFound();
            }
            ViewData["ClientProfileId"] = new SelectList(_context.ClientProfiles, "Id", "FullName", measurementCard.ClientProfileId);
            return View(measurementCard);
        }

        // POST: MeasurementCards/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MeasurementCard measurementCard)
        {
            if (id != measurementCard.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(measurementCard);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MeasurementCardExists(measurementCard.Id))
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
            ViewData["ClientProfileId"] = new SelectList(_context.ClientProfiles, "Id", "FullName", measurementCard.ClientProfileId);
            return View(measurementCard);
        }

        // GET: MeasurementCards/Delete/5
        [Authorize(Roles = "Tailor")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var measurementCard = await _context.MeasurementCards
                .Include(m => m.ClientProfile)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (measurementCard == null)
            {
                return NotFound();
            }

            return View(measurementCard);
        }

        // POST: MeasurementCards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var measurementCard = await _context.MeasurementCards.FindAsync(id);
            if (measurementCard != null)
            {
                _context.MeasurementCards.Remove(measurementCard);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MeasurementCardExists(int id)
        {
            return _context.MeasurementCards.Any(e => e.Id == id);
        }
    }
}
