using System.ComponentModel.DataAnnotations;

namespace BibliotekaApi.Dtos;

public class CopyRequest
{
    [Required(ErrorMessage = "Książka jest wymagana.")]
    public int? BookId { get; set; }
}
