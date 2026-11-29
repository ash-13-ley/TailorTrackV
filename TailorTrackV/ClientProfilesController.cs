using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TailorTrackV.Data;
using TailorTrackV.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace TailorTrackV
{
    public class ClientProfilesController : Controller
    {

        private readonly UserManager<IdentityUser> _userManager;

        private readonly ApplicationDbContext _context;

        public ClientProfilesController(
    ApplicationDbContext context,
    UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;

        }


        public async Task<IActionResult> MyProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var profile = await _context.ClientProfiles
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (profile == null)
            {
                return NotFound();
            }

            return View(profile);
        }

        // GET: ClientProfiles
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.ClientProfiles.Include(c => c.User);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: ClientProfiles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clientProfile = await _context.ClientProfiles
                .Include(c => c.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clientProfile == null)
            {
                return NotFound();
            }

            return View(clientProfile);
        }

        // GET: ClientProfiles/Create
        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id");
            return View();
        }

        // POST: ClientProfiles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClientProfile clientProfile)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return Content(string.Join(" | ", errors));
            }

            try
            {
                clientProfile.UserId = _userManager.GetUserId(User);

                _context.Add(clientProfile);
                var user =
                await _userManager.GetUserAsync(User);

                clientProfile.UserId = user.Id;
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return Content(ex.InnerException?.Message ?? ex.Message);
            }
        }

        // GET: ClientProfiles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clientProfile = await _context.ClientProfiles.FindAsync(id);
            if (clientProfile == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", clientProfile.UserId);
            return View(clientProfile);
        }



        public async Task<IActionResult> EditProfile(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var profile = await _context.ClientProfiles.FindAsync(id);

            if (profile == null)
            {
                return NotFound();
            }

            return View(profile);
        }

        // POST: ClientProfiles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(
        int id,
        ClientProfile clientProfile)
        {
            if (id != clientProfile.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingProfile =
                await _context.ClientProfiles.FindAsync(id);

                if (existingProfile == null)
                {
                    return NotFound();
                }

                existingProfile.FullName = clientProfile.FullName;
                existingProfile.Address = clientProfile.Address;
                existingProfile.ContactNumber = clientProfile.ContactNumber;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(MyProfile));
            }
            return View(clientProfile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UserId,FullName,Address,ContactNumber")] ClientProfile clientProfile)
        {
            if (id != clientProfile.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (ModelState.IsValid)
                    {
                        var existingProfile =
                            await _context.ClientProfiles.FindAsync(id);

                        if (existingProfile == null)
                        {
                            return NotFound();
                        }

                        existingProfile.FullName = clientProfile.FullName;
                        existingProfile.Address = clientProfile.Address;
                        existingProfile.ContactNumber = clientProfile.ContactNumber;

                        await _context.SaveChangesAsync();

                        return RedirectToAction(nameof(Index));
                    }
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClientProfileExists(clientProfile.Id))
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
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", clientProfile.UserId);
            return View(clientProfile);
        }

        // GET: ClientProfiles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clientProfile = await _context.ClientProfiles
                .Include(c => c.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clientProfile == null)
            {
                return NotFound();
            }

            return View(clientProfile);
        }

        // POST: ClientProfiles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clientProfile = await _context.ClientProfiles.FindAsync(id);
            if (clientProfile != null)
            {
                _context.ClientProfiles.Remove(clientProfile);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClientProfileExists(int id)
        {
            return _context.ClientProfiles.Any(e => e.Id == id);
        }

        
    }
}


