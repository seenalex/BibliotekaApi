using System.ComponentModel.DataAnnotations;

namespace BibliotekaApi.Dtos;

public class BookRequest
{
    [Required(ErrorMessage = "Tytuł jest wymagany.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Rok jest wymagany.")]
    [Range(0, int.MaxValue, ErrorMessage = "Rok nie może być ujemny.")]
    public int? Year { get; set; }

    [Required(ErrorMessage = "Autor jest wymagany.")]
    public int? AuthorId { get; set; }
}
