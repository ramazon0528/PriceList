namespace Application.DTO;

public class ProductResult<T>
{
    public ICollection<T> Products { get; set; } = [];
    public int TotalProducts { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
}
