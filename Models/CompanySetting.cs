namespace KrishIndustriesApi.Models;

public class CompanySetting : Entity
{
    public string CompanyName { get; set; } = "Krish Industries";
    public string? Logo { get; set; }
    public string? Phone { get; set; }
    public string? Whatsapp { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? GSTNumber { get; set; }
    public string? GoogleMap { get; set; }
    public string? Facebook { get; set; }
    public string? Instagram { get; set; }
    public string? LinkedIn { get; set; }
    public string? Youtube { get; set; }
    public string? SEOTitle { get; set; }
    public string? SEODescription { get; set; }
}
