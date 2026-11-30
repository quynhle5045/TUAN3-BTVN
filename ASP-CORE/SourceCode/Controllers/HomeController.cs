using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _31241025045_LeDiemQuynh.Data;
using _31241025045_LeDiemQuynh.Models;

namespace _31241025045_LeDiemQuynh.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    public HomeController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var products = await _context.Movies.Include(x => x.GenreObj).OrderByDescending(x => x.Rated).ThenBy(x => x.ID).Take(6).ToListAsync();
        return View(products);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
