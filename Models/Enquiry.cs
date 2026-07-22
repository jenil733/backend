namespace KrishIndustriesApi.Models;

public class Enquiry : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Location { get; set; }
    public string? ProductInterest { get; set; }
    public string? Message { get; set; }
    public string Status { get; set; } = "Pending";
    public string? AdminNote { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
