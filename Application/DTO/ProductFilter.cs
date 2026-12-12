namespace Application.DTO;

public enum ProductSort
{
    Name,
    Barcode,
    Price,
}

public class ProductFilter
{
    public string? Search { get; set; } = string.Empty;

    public int? CategoryId { get; set; }

    public int CurrentPage { get; set; } = 1;
    public int ItemsPerPage { get; set; } = 3;

    public ProductSort SortType { get; set; } = ProductSort.Name;
    public bool SortDescending { get; set; } = false;
}
