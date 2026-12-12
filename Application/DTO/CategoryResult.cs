using Domain.Models;

namespace Application.DTO;

public class CategoryResult<T>
{
    public ICollection<T> Categories { get; set; } = [];
    public int TotalCategories { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
}
