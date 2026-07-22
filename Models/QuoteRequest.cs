namespace KrishIndustriesApi.Models;

public class QuoteRequest : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Whatsapp { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? ProjectType { get; set; }
    public string? ProductType { get; set; }
    public int NumberOfWindows { get; set; }
    public int NumberOfDoors { get; set; }
    public string? PreferredColor { get; set; }
    public string? GlassType { get; set; }
    public decimal? Budget { get; set; }
    public string? Message { get; set; }
    public string? UploadedFile { get; set; }
    public string Status { get; set; } = "Pending";
    public string? AdminNote { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
