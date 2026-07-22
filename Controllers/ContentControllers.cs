using System.Text;
using KrishIndustriesApi.Data;
using KrishIndustriesApi.DTOs;
using KrishIndustriesApi.Interfaces;
using KrishIndustriesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KrishIndustriesApi.Controllers;

[ApiController, Route("api/gallery")]
public class GalleryController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(
            new ApiResponse(
                true,
                "Gallery retrieved",
                await db.GalleryImages.AsNoTracking().ToListAsync()
            )
        );

    [Authorize, HttpPost]
    public async Task<IActionResult> Post(GalleryImage x)
    {
        x.Id = 0;
        db.Add(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Image created", x));
    }

    [Authorize, HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, GalleryImage d)
    {
        var x = await db.GalleryImages.FindAsync(id);
        if (x is null)
            return NotFound();
        db.Entry(x).CurrentValues.SetValues(d);
        x.Id = id;
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Image updated", x));
    }

    [Authorize, HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.GalleryImages.FindAsync(id);
        if (x is null)
            return NotFound();
        db.Remove(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Image deleted"));
    }
}

[ApiController, Route("api/testimonials")]
public class TestimonialsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(
            new ApiResponse(
                true,
                "Testimonials retrieved",
                await db.Testimonials.AsNoTracking().ToListAsync()
            )
        );

    [Authorize, HttpPost]
    public async Task<IActionResult> Post(Testimonial x)
    {
        x.Id = 0;
        db.Add(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Testimonial created", x));
    }

    [Authorize, HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, Testimonial d)
    {
        var x = await db.Testimonials.FindAsync(id);
        if (x is null)
            return NotFound();
        db.Entry(x).CurrentValues.SetValues(d);
        x.Id = id;
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Testimonial updated", x));
    }

    [Authorize, HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Testimonials.FindAsync(id);
        if (x is null)
            return NotFound();
        db.Remove(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Testimonial deleted"));
    }
}

[ApiController, Route("api/homepage")]
public class HomepageController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var content = await db.HomeContents.FirstOrDefaultAsync();
        var data = new
        {
            content,
            featuredProducts = await db
                .Products.Where(x => x.IsFeatured && x.IsPublished)
                .Take(8)
                .ToListAsync(),
            featuredProjects = await db
                .Projects.Where(x => x.Featured && x.Published)
                .Take(8)
                .ToListAsync(),
            testimonials = await db.Testimonials.Where(x => x.Published).ToListAsync(),
        };
        return Ok(new ApiResponse(true, "Homepage retrieved", data));
    }

    [Authorize, HttpPut]
    public async Task<IActionResult> Put(HomeContent d)
    {
        var x = await db.HomeContents.FirstAsync();
        d.Id = x.Id;
        db.Entry(x).CurrentValues.SetValues(d);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Homepage updated", x));
    }
}

[ApiController, Route("api/company-settings")]
public class CompanySettingsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(new ApiResponse(true, "Settings retrieved", await db.CompanySettings.FirstAsync()));

    [Authorize, HttpPut]
    public async Task<IActionResult> Put(CompanySetting d)
    {
        var x = await db.CompanySettings.FirstAsync();
        d.Id = x.Id;
        db.Entry(x).CurrentValues.SetValues(d);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Settings updated", x));
    }
}

[ApiController, Route("api/enquiries")]
public class EnquiriesController(AppDbContext db, AutoMapper.IMapper map) : ControllerBase
{
    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Post(EnquiryDto d)
    {
        var x = map.Map<Enquiry>(d);
        db.Add(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Enquiry submitted", new { x.Id }));
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(
            new ApiResponse(
                true,
                "Enquiries retrieved",
                await db.Enquiries.OrderByDescending(x => x.CreatedAt).ToListAsync()
            )
        );

    [Authorize, HttpPut("{id:int}/status")]
    public async Task<IActionResult> Status(int id, StatusDto d)
    {
        var x = await db.Enquiries.FindAsync(id);
        if (x is null)
            return NotFound();
        x.Status = d.Status;
        x.AdminNote = d.AdminNote;
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Enquiry updated", x));
    }

    [Authorize, HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Enquiries.FindAsync(id);
        if (x is null)
            return NotFound();
        db.Remove(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Enquiry deleted"));
    }

    [Authorize, HttpGet("export")]
    public async Task<IActionResult> Export()
    {
        var rows = await db.Enquiries.OrderByDescending(x => x.CreatedAt).ToListAsync();
        var s = new StringBuilder(
            "Id,Name,Phone,Email,Location,ProductInterest,Status,CreatedAt\n"
        );
        foreach (var x in rows)
            s.AppendLine(
                string.Join(
                    ',',
                    x.Id,
                    C(x.Name),
                    C(x.Phone),
                    C(x.Email),
                    C(x.Location),
                    C(x.ProductInterest),
                    C(x.Status),
                    x.CreatedAt.ToString("O")
                )
            );
        return File(Encoding.UTF8.GetBytes(s.ToString()), "text/csv", "enquiries.csv");
    }

    static string C(string? s) => $"\"{(s ?? "").Replace("\"", "\"\"")}\"";
}

[ApiController, Route("api/quotes")]
public class QuotesController(AppDbContext db, AutoMapper.IMapper map) : ControllerBase
{
    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Post(QuoteDto d)
    {
        var x = map.Map<QuoteRequest>(d);
        db.Add(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Quote request submitted", new { x.Id }));
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(
            new ApiResponse(
                true,
                "Quotes retrieved",
                await db.QuoteRequests.OrderByDescending(x => x.CreatedAt).ToListAsync()
            )
        );

    [Authorize, HttpPut("{id:int}/status")]
    public async Task<IActionResult> Status(int id, StatusDto d)
    {
        var x = await db.QuoteRequests.FindAsync(id);
        if (x is null)
            return NotFound();
        x.Status = d.Status;
        x.AdminNote = d.AdminNote;
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Quote updated", x));
    }

    [Authorize, HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.QuoteRequests.FindAsync(id);
        if (x is null)
            return NotFound();
        db.Remove(x);
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Quote deleted"));
    }
}

[ApiController, Route("api/uploads"), Authorize]
public class UploadsController(IFileService files) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Upload(
        IFormFile file,
        [FromForm] string folder = "general",
        CancellationToken ct = default
    ) =>
        Ok(
            new ApiResponse(
                true,
                "File uploaded",
                new { url = await files.SaveAsync(file, folder, ct) }
            )
        );
}

[ApiController, Route("api/dashboard"), Authorize]
public class DashboardController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var from = DateTime.UtcNow.AddMonths(-11);
        var monthly = await db
            .Enquiries.Where(x => x.CreatedAt >= from)
            .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
            })
            .ToListAsync();
        var data = new
        {
            totalProducts = await db.Products.CountAsync(),
            totalCategories = await db.Categories.CountAsync(),
            totalProjects = await db.Projects.CountAsync(),
            totalEnquiries = await db.Enquiries.CountAsync(),
            pendingQuotes = await db.QuoteRequests.CountAsync(x => x.Status == "Pending"),
            completedQuotes = await db.QuoteRequests.CountAsync(x => x.Status == "Completed"),
            recentEnquiries = await db
                .Enquiries.OrderByDescending(x => x.CreatedAt)
                .Take(10)
                .ToListAsync(),
            monthlyStatistics = monthly,
            chartsData = monthly,
        };
        return Ok(new ApiResponse(true, "Dashboard retrieved", data));
    }
}
