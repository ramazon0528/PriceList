namespace Application.DTO;

public class CategoryFilter
{
    public string? Search { get; set; }

    public int CurrentPage { get; set; } = 1;
    public int ItemsPerPage { get; set; } = 3;

    public bool SortBy { get; set; }
}
