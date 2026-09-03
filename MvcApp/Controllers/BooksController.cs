using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcApp.Data;
using MvcApp.Models;

namespace MvcApp.Controllers;

public class BooksController : Controller
{
    private readonly LibraryContext _context;

    public BooksController(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, string? genre)
    {
        var books = _context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            books = books.Where(book =>
                book.Title.Contains(search) ||
                book.Author.Contains(search) ||
                (book.Isbn != null && book.Isbn.Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(genre))
        {
            books = books.Where(book => book.Genre == genre);
        }

        ViewData["Search"] = search;
        ViewData["Genre"] = genre;
        ViewData["Genres"] = await _context.Books
            .Select(book => book.Genre)
            .Distinct()
            .OrderBy(name => name)
            .ToListAsync();

        return View(await books.OrderBy(book => book.Title).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.Books.FirstOrDefaultAsync(item => item.Id == id);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Title,Author,Genre,Year,Isbn,Copies,Summary")] Book book)
    {
        if (!ModelState.IsValid)
        {
            return View(book);
        }

        _context.Add(book);
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = $"Added “{book.Title}” to the catalog.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Title,Author,Genre,Year,Isbn,Copies,Summary")] Book book)
    {
        if (id != book.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(book);
        }

        try
        {
            _context.Update(book);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Books.AnyAsync(item => item.Id == book.Id))
            {
                return NotFound();
            }

            throw;
        }

        TempData["StatusMessage"] = $"Updated “{book.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.Books.FirstOrDefaultAsync(item => item.Id == id);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is not null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            TempData["StatusMessage"] = $"Removed “{book.Title}” from the catalog.";
        }

        return RedirectToAction(nameof(Index));
    }
}
