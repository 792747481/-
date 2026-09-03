using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcApp.Data;
using MvcApp.Models;

namespace MvcApp.Controllers;

public class HomeController : Controller
{
    private readonly LibraryContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(LibraryContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _context.Books
            .OrderBy(book => book.Title)
            .ToListAsync();

        ViewData["TotalBooks"] = books.Count;
        ViewData["AvailableBooks"] = books.Count(book => book.Copies > 0);
        ViewData["Genres"] = books.Select(book => book.Genre).Distinct().Count();

        return View(books.Take(6).ToList());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
