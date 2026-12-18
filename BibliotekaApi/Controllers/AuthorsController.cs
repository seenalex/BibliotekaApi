using BibliotekaApi.Data;
using BibliotekaApi.Dtos;
using BibliotekaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaApi.Controllers;

[ApiController]
[Route("authors")]
public class AuthorsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AuthorResponse>>> GetAll()
    {
        var authors = await db.Authors.AsNoTracking().OrderBy(a => a.Id).ToListAsync();
        return authors.Select(AuthorResponse.From).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorResponse>> GetById(int id)
    {
        var author = await db.Authors.FindAsync(id);
        if (author is null)
        {
            return NotFound();
        }

        return AuthorResponse.From(author);
    }

    [HttpPost]
    public async Task<ActionResult<AuthorResponse>> Create(AuthorRequest request)
    {
        var author = new Author { FirstName = request.FirstName, LastName = request.LastName };

        db.Authors.Add(author);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = author.Id }, AuthorResponse.From(author));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AuthorRequest request)
    {
        var author = await db.Authors.FindAsync(id);
        if (author is null)
        {
            return NotFound();
        }

        author.FirstName = request.FirstName;
        author.LastName = request.LastName;
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await db.Authors.FindAsync(id);
        if (author is null)
        {
            return NotFound();
        }

        db.Authors.Remove(author);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
