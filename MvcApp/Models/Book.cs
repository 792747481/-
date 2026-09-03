using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcApp.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Genre { get; set; } = string.Empty;

    [Display(Name = "Published")]
    [Range(1450, 2100)]
    public int Year { get; set; }

    [Display(Name = "ISBN")]
    [StringLength(20)]
    public string? Isbn { get; set; }

    [Range(0, 1000)]
    public int Copies { get; set; }

    [StringLength(600)]
    public string? Summary { get; set; }

    [NotMapped]
    [Display(Name = "Available")]
    public bool IsAvailable => Copies > 0;
}
