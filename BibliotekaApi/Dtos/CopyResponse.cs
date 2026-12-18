using BibliotekaApi.Models;

namespace BibliotekaApi.Dtos;

public record CopyResponse(int Id, BookResponse Book)
{
    public static CopyResponse From(Copy copy) =>
        new(copy.Id, BookResponse.From(copy.Book));
}
