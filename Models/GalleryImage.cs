namespace KrishIndustriesApi.Models;

public class GalleryImage : Entity
{
    public string Title { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Published { get; set; } = true;
}
