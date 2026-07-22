namespace KrishIndustriesApi.Models;

public class Project : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? Location { get; set; }
    public string? CustomerName { get; set; }
    public string? Description { get; set; }
    public DateTime? CompletionDate { get; set; }
    public string? MainImage { get; set; }
    public bool Featured { get; set; }
    public bool Published { get; set; } = true;
    public ICollection<ProjectImage> Images { get; set; } = [];
}
