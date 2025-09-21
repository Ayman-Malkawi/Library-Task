using Library.Infrastructure.Models;
using System.ComponentModel.DataAnnotations;

public partial class Book
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Author { get; set; } = string.Empty;

    public DateTime PublishedDate { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
}
