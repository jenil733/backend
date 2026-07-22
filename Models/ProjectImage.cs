namespace KrishIndustriesApi.Models;

public class ProjectImage : Entity
{
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
