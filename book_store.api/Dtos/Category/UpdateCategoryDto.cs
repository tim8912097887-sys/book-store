using System.ComponentModel.DataAnnotations;

namespace book_store.api.Dtos.Category;

public sealed record class UpdateCategoryDto
{
   [Required(ErrorMessage = "Category name is required.")]
    [StringLength(
        60,
        MinimumLength = 3,
        ErrorMessage = "Category name must be between 3 and 60 characters."
    )]
    public string Name { get; init; } = string.Empty;
}
