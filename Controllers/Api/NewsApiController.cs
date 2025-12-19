using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsPortal.Data;
using NewsPortal.Models.DTOs;
using Microsoft.EntityFrameworkCore;


[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

[Route("api/news")]
[ApiController]
public class NewsApiController : ControllerBase
{
    private readonly ApplicationDbContext db;
    public NewsApiController(ApplicationDbContext db) => this.db = db;

    [HttpGet]
    public IActionResult GetAll() =>
        Ok(db.News
            .Include(n => n.Category)
            .Include(n => n.Country)
            .Where(n => n.IsPublished)
            .Select(n => new NewsDto
            {
                NewsId = n.NewsId,
                Title = n.Title,
                Slug = n.Slug,
                Summary = n.Summary,
                Content = n.Content,
                Category = n.Category.Name,
                Country = n.Country.Name,
                PublishedAt = n.PublishedAt
            }));
}
