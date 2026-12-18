using BibliotekaApi.Data;
using BibliotekaApi.Dtos;
using BibliotekaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaApi.Controllers;

[ApiController]
[Route("books")]
public class BooksController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BookResponse>>> GetAll([FromQuery] int? authorId)
    {
        IQueryable<Book> query = db.Books.AsNoTracking().Include(b => b.Author);

        if (authorId is not null)
        {
            query = query.Where(b => b.AuthorId == authorId);
        }

        var books = await query.OrderBy(b => b.Id).ToListAsync();
        return books.Select(BookResponse.From).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookResponse>> GetById(int id)
    {
        var book = await db.Books.AsNoTracking()
            .Include(b => b.Author)
            .SingleOrDefaultAsync(b => b.Id == id);
        if (book is null)
        {
            return NotFound();
        }

        return BookResponse.From(book);
    }

    [HttpPost]
    public async Task<ActionResult<BookResponse>> Create(BookRequest request)
    {
        var author = await db.Authors.FindAsync(request.AuthorId!.Value);
        if (author is null)
        {
            return AuthorNotFound();
        }

        var book = new Book { Title = request.Title, Year = request.Year!.Value, Author = author };

        db.Books.Add(book);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, BookResponse.From(book));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BookRequest request)
    {
        var book = await db.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        var author = await db.Authors.FindAsync(request.AuthorId!.Value);
        if (author is null)
        {
            return AuthorNotFound();
        }

        book.Title = request.Title;
        book.Year = request.Year!.Value;
        book.Author = author;
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await db.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        db.Books.Remove(book);
        await db.SaveChangesAsync();

        return NoContent();
    }

    private ActionResult AuthorNotFound()
    {
        ModelState.AddModelError("authorId", "Autor o podanym id nie istnieje.");
        return ValidationProblem(ModelState);
    }
}
