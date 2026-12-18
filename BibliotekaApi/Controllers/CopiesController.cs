using BibliotekaApi.Data;
using BibliotekaApi.Dtos;
using BibliotekaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaApi.Controllers;

[ApiController]
[Route("copies")]
public class CopiesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CopyResponse>>> GetAll()
    {
        var copies = await db.Copies.AsNoTracking()
            .Include(c => c.Book)
            .ThenInclude(b => b.Author)
            .OrderBy(c => c.Id)
            .ToListAsync();
        return copies.Select(CopyResponse.From).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CopyResponse>> GetById(int id)
    {
        var copy = await db.Copies.AsNoTracking()
            .Include(c => c.Book)
            .ThenInclude(b => b.Author)
            .SingleOrDefaultAsync(c => c.Id == id);
        if (copy is null)
        {
            return NotFound();
        }

        return CopyResponse.From(copy);
    }

    [HttpPost]
    public async Task<ActionResult<CopyResponse>> Create(CopyRequest request)
    {
        var book = await FindBookAsync(request.BookId!.Value);
        if (book is null)
        {
            return BookNotFound();
        }

        var copy = new Copy { Book = book };

        db.Copies.Add(copy);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = copy.Id }, CopyResponse.From(copy));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CopyRequest request)
    {
        var copy = await db.Copies.FindAsync(id);
        if (copy is null)
        {
            return NotFound();
        }

        var book = await FindBookAsync(request.BookId!.Value);
        if (book is null)
        {
            return BookNotFound();
        }

        copy.Book = book;
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var copy = await db.Copies.FindAsync(id);
        if (copy is null)
        {
            return NotFound();
        }

        db.Copies.Remove(copy);
        await db.SaveChangesAsync();

        return NoContent();
    }

    private Task<Book?> FindBookAsync(int id) =>
        db.Books.Include(b => b.Author).SingleOrDefaultAsync(b => b.Id == id);

    private ActionResult BookNotFound()
    {
        ModelState.AddModelError("bookId", "Książka o podanym id nie istnieje.");
        return ValidationProblem(ModelState);
    }
}
