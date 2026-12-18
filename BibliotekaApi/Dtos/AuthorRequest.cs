using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BibliotekaApi.Dtos;

public class AuthorRequest
{
    [Required(ErrorMessage = "Imię jest wymagane.")]
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Nazwisko jest wymagane.")]
    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = "";
}
