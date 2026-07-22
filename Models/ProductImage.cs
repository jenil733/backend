namespace KrishIndustriesApi.Models;

public class ProductImage : Entity
{
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
