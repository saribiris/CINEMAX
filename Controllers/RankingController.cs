using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CINEMAX.Data;

namespace CINEMAX.Controllers
{
    [Authorize]
    public class RankingController : Controller
    {
        private readonly AppDbContext _context;
        public RankingController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var top = await _context.Movies.Include(m => m.Ratings)
                .Where(m => m.Ratings.Any())
                .Select(m => new {
                    m.Title,
                    Average = m.Ratings.Average(r => r.Score),
                    Count = m.Ratings.Count
                })
                .OrderByDescending(x => x.Average)
                .ThenByDescending(x => x.Count)
                .Take(5)
                .ToListAsync();

            ViewBag.Labels = top.Select(t => t.Title).ToArray();
            ViewBag.Data = top.Select(t => Math.Round(t.Average,2)).ToArray();
            ViewBag.Counts = top.Select(t => t.Count).ToArray();
            ViewBag.TopTitle = top.FirstOrDefault()?.Title ?? "Sin datos";
            return View();
        }
    }
}
