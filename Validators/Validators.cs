using FluentValidation;
using KrishIndustriesApi.DTOs;

namespace KrishIndustriesApi.Validators;

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class ProductValidator : AbstractValidator<ProductDto>
{
    public ProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Slug).NotEmpty().Matches("^[a-z0-9-]+$");
        RuleFor(x => x.CategoryId).GreaterThan(0);
    }
}

public class CategoryValidator : AbstractValidator<CategoryDto>
{
    public CategoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Slug).NotEmpty().Matches("^[a-z0-9-]+$");
    }
}

public class ProjectValidator : AbstractValidator<ProjectDto>
{
    public ProjectValidator()
    {
        RuleFor(x => x.Title).NotEmpty();
        RuleFor(x => x.Slug).NotEmpty().Matches("^[a-z0-9-]+$");
    }
}

public class EnquiryValidator : AbstractValidator<EnquiryDto>
{
    public EnquiryValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}

public class QuoteValidator : AbstractValidator<QuoteDto>
{
    public QuoteValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Phone).NotEmpty();
        RuleFor(x => x.NumberOfDoors).GreaterThanOrEqualTo(0);
        RuleFor(x => x.NumberOfWindows).GreaterThanOrEqualTo(0);
    }
}

public class ChangePasswordValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty();
        RuleFor(x => x.NewPassword)
            .MinimumLength(8)
            .Matches("[A-Z]")
            .Matches("[a-z]")
            .Matches("[0-9]");
    }
}

public class ProfileValidator : AbstractValidator<ProfileDto>
{
    public ProfileValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Phone).MaximumLength(20);
    }
}

public class StatusValidator : AbstractValidator<StatusDto>
{
    public StatusValidator()
    {
        RuleFor(x => x.Status).NotEmpty().MaximumLength(50);
        RuleFor(x => x.AdminNote).MaximumLength(2000);
    }
}

public class GalleryValidator : AbstractValidator<Models.GalleryImage>
{
    public GalleryValidator()
    {
        RuleFor(x => x.Title).NotEmpty();
        RuleFor(x => x.ImageUrl).NotEmpty();
    }
}

public class TestimonialValidator : AbstractValidator<Models.Testimonial>
{
    public TestimonialValidator()
    {
        RuleFor(x => x.CustomerName).NotEmpty();
        RuleFor(x => x.Review).NotEmpty();
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
    }
}
