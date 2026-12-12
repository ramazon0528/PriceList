namespace Application.DTO;

public class ProductDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public decimal Price { get; set; }
    public long Barcode { get; set; }
    public int CategoryId { get; set; }
}
