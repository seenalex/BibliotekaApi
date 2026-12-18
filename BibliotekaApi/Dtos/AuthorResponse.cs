using System.Text.Json.Serialization;
using BibliotekaApi.Models;

namespace BibliotekaApi.Dtos;

public record AuthorResponse(
    int Id,
    [property: JsonPropertyName("first_name")] string FirstName,
    [property: JsonPropertyName("last_name")] string LastName)
{
    public static AuthorResponse From(Author author) =>
        new(author.Id, author.FirstName, author.LastName);
}
