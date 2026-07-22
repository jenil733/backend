namespace KrishIndustriesApi.Models;

public class Testimonial : Entity
{
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerLocation { get; set; }
    public string? CustomerImage { get; set; }
    public int Rating { get; set; }
    public string Review { get; set; } = string.Empty;
    public bool Published { get; set; } = true;
}
