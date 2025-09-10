using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CINEMAX.Data;
using CINEMAX.Models;
using CINEMAX.Models.ViewModels;

namespace CINEMAX.Controllers
{
    public class MoviesController : Controller
    {
        private readonly AppDbContext _context;
        private const int DefaultPageSize = 8;

        public MoviesController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index(string? search, string? genre, int page = 1, int pageSize = DefaultPageSize)
        {
            var query = _context.Movies.Include(m => m.Ratings).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(m => m.Title.Contains(search));

            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(m => m.Genre == genre);

            var total = await query.CountAsync();
            var movies = await query.OrderBy(m => m.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new MovieListVM
            {
                Page = page,
                TotalPages = (int)Math.Ceiling(total / (double)pageSize),
                Search = search,
                Genre = genre,
                Movies = movies.Select(m => new MovieListVM.MovieCard {
                    Id = m.Id,
                    Title = m.Title,
                    Genre = m.Genre,
                    Director = m.Director,
                    Synopsis = m.Synopsis,
                    PosterUrl = m.PosterUrl,
                    Average = m.Ratings.Any() ? Math.Round(m.Ratings.Average(r => r.Score),2) : 0,
                    Votes = m.Ratings.Count
                })
            };

            ViewBag.Genres = await _context.Movies.Select(m => m.Genre).Distinct().OrderBy(g => g).ToListAsync();
            return View(vm);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies.Include(m => m.Ratings).FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Director,Genre,Synopsis,PosterUrl")] Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Director,Genre,Synopsis,PosterUrl")] Movie movie)
        {
            if (id != movie.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Movies.Any(e => e.Id == movie.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rate(int movieId, int score, string? name)
        {
            var rating = new Rating
            {
                MovieId = movieId,
                Score = Math.Clamp(score, 1, 5),
                UserId = User?.Identity?.IsAuthenticated == true ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value : null,
                AnonymousName = User?.Identity?.IsAuthenticated == true ? null : (string.IsNullOrWhiteSpace(name) ? "Anónimo" : name!.Trim())
            };
            _context.Ratings.Add(rating);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = movieId });
        }
    }
}
