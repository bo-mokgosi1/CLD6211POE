namespace CLD6211POE.Controllers
{
    using global::CLDV6211POE.Models;
    using global::CLDV6211POE.Services;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    namespace CLDV6211POE.Controllers
    {
        public class VenuesController : Controller
        {
            private readonly ApplicationDbContext _context;
            private readonly BlobStorageService _blobService;

            public VenuesController(ApplicationDbContext context,
                BlobStorageService blobService)
            {
                _context = context;
                _blobService = blobService;
            }

            // GET: Venues
            public async Task<IActionResult> Index(string searchString)
            {
                try
                {
                    var venues = from v in _context.Venues select v;

                    if (!string.IsNullOrEmpty(searchString))
                    {
                        venues = venues.Where(v =>
                            v.Name.Contains(searchString) ||
                            v.Location.Contains(searchString));
                    }

                    ViewData["CurrentFilter"] = searchString;
                    return View(await venues.ToListAsync());
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error loading venues: {ex.Message}";
                    return View(new List<Venue>());
                }
            }

            // GET: Venues/Details/5
            public async Task<IActionResult> Details(int? id)
            {
                try
                {
                    if (id == null)
                        return NotFound();

                    var venue = await _context.Venues
                        .Include(v => v.Events)
                        .FirstOrDefaultAsync(m => m.VenueId == id);

                    if (venue == null)
                        return NotFound();

                    return View(venue);
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error loading venue: {ex.Message}";
                    return RedirectToAction(nameof(Index));
                }
            }

            // GET: Venues/Create
            public IActionResult Create()
            {
                return View();
            }

            // POST: Venues/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(Venue venue, IFormFile? imageFile)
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
                                return View(venue);
                            }
                            venue.ImageUrl = await _blobService.UploadImageAsync(imageFile);
                        }

                        _context.Add(venue);
                        await _context.SaveChangesAsync();
                        TempData["Success"] = "Venue created successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating venue: {ex.Message}");
                }

                return View(venue);
            }

            // GET: Venues/Edit/5
            public async Task<IActionResult> Edit(int? id)
            {
                try
                {
                    if (id == null)
                        return NotFound();

                    var venue = await _context.Venues.FindAsync(id);
                    if (venue == null)
                        return NotFound();

                    return View(venue);
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error loading venue: {ex.Message}";
                    return RedirectToAction(nameof(Index));
                }
            }

            // POST: Venues/Edit/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit(int id, Venue venue, IFormFile? imageFile)
            {
                if (id != venue.VenueId)
                    return NotFound();

                try
                {
                    if (ModelState.IsValid)
                    {
                        if (imageFile != null && imageFile.Length > 0)
                        {
                            if (!string.IsNullOrEmpty(venue.ImageUrl))
                                await _blobService.DeleteImageAsync(venue.ImageUrl);

                            venue.ImageUrl = await _blobService.UploadImageAsync(imageFile);
                        }

                        _context.Update(venue);
                        await _context.SaveChangesAsync();
                        TempData["Success"] = "Venue updated successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating venue: {ex.Message}");
                }

                return View(venue);
            }

            // GET: Venues/Delete/5
            public async Task<IActionResult> Delete(int? id)
            {
                try
                {
                    if (id == null)
                        return NotFound();

                    var venue = await _context.Venues
                        .FirstOrDefaultAsync(m => m.VenueId == id);

                    if (venue == null)
                        return NotFound();

                    return View(venue);
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error loading venue: {ex.Message}";
                    return RedirectToAction(nameof(Index));
                }
            }

            // POST: Venues/Delete/5
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                try
                {
                    var venue = await _context.Venues.FindAsync(id);
                    if (venue != null)
                    {
                        if (!string.IsNullOrEmpty(venue.ImageUrl))
                            await _blobService.DeleteImageAsync(venue.ImageUrl);

                        _context.Venues.Remove(venue);
                        await _context.SaveChangesAsync();
                        TempData["Success"] = "Venue deleted successfully!";
                    }
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error deleting venue: {ex.Message}";
                }

                return RedirectToAction(nameof(Index));
            }
        }
    }
}