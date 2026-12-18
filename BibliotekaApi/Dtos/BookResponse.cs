using BibliotekaApi.Models;

namespace BibliotekaApi.Dtos;

public record BookResponse(int Id, string Title, int Year, AuthorResponse Author)
{
    public static BookResponse From(Book book) =>
        new(book.Id, book.Title, book.Year, AuthorResponse.From(book.Author));
}
