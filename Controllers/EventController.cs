using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CLDV6211POE.Models;
using CLDV6211POE.Services;

namespace CLDV6211POE.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BlobStorageService _blobService;

        public EventsController(ApplicationDbContext context,
            BlobStorageService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        // GET: Events
        public async Task<IActionResult> Index(string searchString)
        {
            try
            {
                var events = _context.Events.Include(e => e.Venue).AsQueryable();

                if (!string.IsNullOrEmpty(searchString))
                {
                    events = events.Where(e =>
                        e.Name.Contains(searchString) ||
                        e.Description.Contains(searchString) ||
                        e.Venue.Name.Contains(searchString));
                }

                ViewData["CurrentFilter"] = searchString;
                return View(await events.ToListAsync());
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading events: {ex.Message}";
                return View(new List<Event>());
            }
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            try
            {
                if (id == null)
                    return NotFound();

                var @event = await _context.Events
                    .Include(e => e.Venue)
                    .FirstOrDefaultAsync(m => m.EventId == id);

                if (@event == null)
                    return NotFound();

                return View(@event);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading event: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "Name");
            return View();
        }

        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event @event, IFormFile? imageFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
                        if (!allowedTypes.Contains(imageFile.ContentType))
                        {
                            ModelState.AddModelError("imageFile",
                                "Only JPEG, PNG and GIF images are allowed.");
                            ViewData["VenueId"] = new SelectList(
                                _context.Venues, "VenueId", "Name", @event.VenueId);
                            return View(@event);
                        }
                        @event.ImageUrl = await _blobService.UploadImageAsync(imageFile);
                    }

                    _context.Add(@event);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Event created successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error creating event: {ex.Message}");
            }

            ViewData["VenueId"] = new SelectList(
                _context.Venues, "VenueId", "Name", @event.VenueId);
            return View(@event);
        }

        // GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            try
            {
                if (id == null)
                    return NotFound();

                var @event = await _context.Events.FindAsync(id);
                if (@event == null)
                    return NotFound();

                ViewData["VenueId"] = new SelectList(
                    _context.Venues, "VenueId", "Name", @event.VenueId);
                return View(@event);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading event: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event @event, IFormFile? imageFile)
        {
            if (id != @event.EventId)
                return NotFound();

            try
            {
                if (ModelState.IsValid)
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(@event.ImageUrl))
                            await _blobService.DeleteImageAsync(@event.ImageUrl);

                        @event.ImageUrl = await _blobService.UploadImageAsync(imageFile);
                    }

                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Event updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating event: {ex.Message}");
            }

            ViewData["VenueId"] = new SelectList(
                _context.Venues, "VenueId", "Name", @event.VenueId);
            return View(@event);
        }

        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            try
            {
                if (id == null)
                    return NotFound();

                var @event = await _context.Events
                    .Include(e => e.Venue)
                    .FirstOrDefaultAsync(m => m.EventId == id);

                if (@event == null)
                    return NotFound();

                return View(@event);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading event: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var @event = await _context.Events.FindAsync(id);
                if (@event != null)
                {
                    if (!string.IsNullOrEmpty(@event.ImageUrl))
                        await _blobService.DeleteImageAsync(@event.ImageUrl);

                    _context.Events.Remove(@event);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Event deleted successfully!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting event: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}