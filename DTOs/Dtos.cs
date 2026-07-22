using System.ComponentModel.DataAnnotations;

namespace KrishIndustriesApi.DTOs;

public record LoginDto(string Email, string Password);

public record ChangePasswordDto(string CurrentPassword, string NewPassword);

public record ProfileDto(string Name, string? Phone, string? ProfileImage);

public record StatusDto(string Status, string? AdminNote);

public record ImageDto(string ImageUrl);

public class ProductDto
{
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public int CategoryId { get; set; }
    public string? ShortDescription { get; set; }
    public string? FullDescription { get; set; }
    public string? Image { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPublished { get; set; } = true;
    public List<string> Images { get; set; } = [];
}

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? ShortDescription { get; set; }
    public string? FullDescription { get; set; }
    public string? Image { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<string> Images { get; set; } = [];
}

public class CategoryDto
{
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string? Description { get; set; }
    public string? Image { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ProjectDto
{
    public string Title { get; set; } = "";
    public string Slug { get; set; } = "";
    public string? Category { get; set; }
    public string? Location { get; set; }
    public string? CustomerName { get; set; }
    public string? Description { get; set; }
    public DateTime? CompletionDate { get; set; }
    public string? MainImage { get; set; }
    public bool Featured { get; set; }
    public bool Published { get; set; } = true;
    public List<string> Images { get; set; } = [];
}

public class EnquiryDto
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }
    public string? Location { get; set; }
    public string? ProductInterest { get; set; }
    public string? Message { get; set; }
}

public class QuoteDto
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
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
}

public record ApiResponse(bool Success, string Message, object? Data = null, object? Errors = null);

public record PagedResponse<T>(
    IEnumerable<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);
