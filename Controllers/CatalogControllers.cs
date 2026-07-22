using AutoMapper;
using KrishIndustriesApi.Data;
using KrishIndustriesApi.DTOs;
using KrishIndustriesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KrishIndustriesApi.Controllers;

[ApiController, Route("api/products")]
public class ProductsController(AppDbContext db, IMapper map) : ControllerBase
{
    private IQueryable<ProductResponseDto> ProductResponses() =>
        db.Products.AsNoTracking().Select(x => new ProductResponseDto
        {
            Id = x.Id,
            Name = x.Name,
            Slug = x.Slug,
            CategoryId = x.CategoryId,
            CategoryName = x.Category != null ? x.Category.Name : null,
            ShortDescription = x.ShortDescription,
            FullDescription = x.FullDescription,
            Image = x.Image,
            IsFeatured = x.IsFeatured,
            IsPublished = x.IsPublished,
            CreatedAt = x.CreatedAt,
            UpdatedAt = x.UpdatedAt,
            Images = x.Images.Select(image => image.ImageUrl).ToList(),
        });

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] bool? featured = null,
        [FromQuery] string sort = "newest"
    )
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = ProductResponses();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(x => x.Name.ToLower().Contains(search.ToLower()));
        if (categoryId.HasValue)
            q = q.Where(x => x.CategoryId == categoryId);
        if (featured.HasValue)
            q = q.Where(x => x.IsFeatured == featured);
        q = sort switch
        {
            "name" => q.OrderBy(x => x.Name),
            "oldest" => q.OrderBy(x => x.CreatedAt),
            _ => q.OrderByDescending(x => x.CreatedAt),
        };
        var total = await q.CountAsync();
        var data = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(
            new ApiResponse(
                true,
                "Products retrieved",
                new PagedResponse<ProductResponseDto>(
                    data,
                    page,
                    pageSize,
                    total,
                    (int)Math.Ceiling(total / (double)pageSize)
                )
            )
        );
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var x = await ProductResponses().SingleOrDefaultAsync(p => p.Id == id);
        return x is null
            ? NotFound(new ApiResponse(false, "Product not found"))
            : Ok(new ApiResponse(true, "Product retrieved", x));
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Post(ProductDto d)
    {
        var x = map.Map<Product>(d);
        x.Images = d.Images.Select(i => new ProductImage { ImageUrl = i }).ToList();
        db.Add(x);
        await db.SaveChangesAsync();
        var response = await ProductResponses().SingleAsync(product => product.Id == x.Id);
        return CreatedAtAction(
            nameof(Get),
            new { id = x.Id },
            new ApiResponse(true, "Product created", response)
        );
    }

    [Authorize, HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, ProductDto d)
    {
        var x = await db.Products.Include(p => p.Images).SingleOrDefaultAsync(p => p.Id == id);
        if (x is null)
            return NotFound(new ApiResponse(false, "Product not found"));
        map.Map(d, x);
        x.UpdatedAt = DateTime.UtcNow;
        db.ProductImages.RemoveRange(x.Images);
        x.Images = d.Images.Select(i => new ProductImage { ImageUrl = i }).ToList();
        await db.SaveChangesAsync();
        var response = await ProductResponses().SingleAsync(product => product.Id == x.Id);
        return Ok(new ApiResponse(true, "Product updated", response));
    }

    [Authorize, HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Products.FindAsync(id);
        if (x is null)
            return NotFound(new ApiResponse(false, "Product not found"));
        db.Remove(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Product deleted"));
    }
}

[ApiController, Route("api/categories")]
public class CategoriesController(AppDbContext db, IMapper map) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(
            new ApiResponse(
                true,
                "Categories retrieved",
                await db.Categories.AsNoTracking().ToListAsync()
            )
        );

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) =>
        await db.Categories.FindAsync(id) is { } x
            ? Ok(new ApiResponse(true, "Category retrieved", x))
            : NotFound(new ApiResponse(false, "Category not found"));

    [Authorize, HttpPost]
    public async Task<IActionResult> Post(CategoryDto d)
    {
        var x = map.Map<Category>(d);
        db.Add(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Category created", x));
    }

    [Authorize, HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, CategoryDto d)
    {
        var x = await db.Categories.FindAsync(id);
        if (x is null)
            return NotFound();
        map.Map(d, x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Category updated", x));
    }

    [Authorize, HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Categories.FindAsync(id);
        if (x is null)
            return NotFound();
        db.Remove(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Category deleted"));
    }
}

[ApiController, Route("api/projects")]
public class ProjectsController(AppDbContext db, IMapper map) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(
            new ApiResponse(
                true,
                "Projects retrieved",
                await db.Projects.Include(x => x.Images).AsNoTracking().ToListAsync()
            )
        );

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) =>
        await db.Projects.Include(x => x.Images).SingleOrDefaultAsync(x => x.Id == id) is { } x
            ? Ok(new ApiResponse(true, "Project retrieved", x))
            : NotFound(new ApiResponse(false, "Project not found"));

    [Authorize, HttpPost]
    public async Task<IActionResult> Post(ProjectDto d)
    {
        var x = map.Map<Project>(d);
        x.Images = d.Images.Select(i => new ProjectImage { ImageUrl = i }).ToList();
        db.Add(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Project created", x));
    }

    [Authorize, HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, ProjectDto d)
    {
        var x = await db.Projects.Include(x => x.Images).SingleOrDefaultAsync(x => x.Id == id);
        if (x is null)
            return NotFound();
        map.Map(d, x);
        db.ProjectImages.RemoveRange(x.Images);
        x.Images = d.Images.Select(i => new ProjectImage { ImageUrl = i }).ToList();
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Project updated", x));
    }

    [Authorize, HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Projects.FindAsync(id);
        if (x is null)
            return NotFound();
        db.Remove(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Project deleted"));
    }
}
