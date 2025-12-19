using Microsoft.EntityFrameworkCore;
using NewsPortal.Data;
using NewsPortal.Models;
using NewsPortal.Models.DTOs;

namespace NewsPortal.Services
{
    public class NewsQueryService
    {
        private readonly ApplicationDbContext _db;

        public NewsQueryService(ApplicationDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Obtiene todas las noticias públicas sin filtros.
        /// </summary>
        public async Task<List<NewsDto>> GetAllPublishedAsync()
        {
            return await _db.News
                .Where(n => n.IsPublished)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Select(n => new NewsDto
                {
                    NewsId = n.NewsId,
                    Title = n.Title,
                    Slug = n.Slug,
                    Summary = n.Summary,
                    Content = n.Content,
                    Category = n.Category.Name,
                    Country = n.Country.Name,
                    Author = n.Author.UserName,
                    PublishedAt = n.PublishedAt
                })
                .ToListAsync();
        }

        /// <summary>
        /// Filtra noticias por país.
        /// </summary>
        public async Task<List<NewsDto>> GetByCountryAsync(int countryId)
        {
            return await _db.News
                .Where(n => n.IsPublished && n.CountryId == countryId)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Select(n => new NewsDto
                {
                    NewsId = n.NewsId,
                    Title = n.Title,
                    Slug = n.Slug,
                    Summary = n.Summary,
                    Content = n.Content,
                    Category = n.Category.Name,
                    Country = n.Country.Name,
                    Author = n.Author.UserName,
                    PublishedAt = n.PublishedAt
                })
                .ToListAsync();
        }

        /// <summary>
        /// Filtra noticias por categoría.
        /// </summary>
        public async Task<List<NewsDto>> GetByCategoryAsync(int categoryId)
        {
            return await _db.News
                .Where(n => n.IsPublished && n.CategoryId == categoryId)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Select(n => new NewsDto
                {
                    NewsId = n.NewsId,
                    Title = n.Title,
                    Slug = n.Slug,
                    Summary = n.Summary,
                    Content = n.Content,
                    Category = n.Category.Name,
                    Country = n.Country.Name,
                    Author = n.Author.UserName,
                    PublishedAt = n.PublishedAt
                })
                .ToListAsync();
        }

        /// <summary>
        /// Búsqueda de texto en título o contenido.
        /// </summary>
        public async Task<List<NewsDto>> SearchAsync(string term)
        {
            return await _db.News
                .Where(n => n.IsPublished &&
                           (n.Title.Contains(term) || n.Content.Contains(term)))
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Select(n => new NewsDto
                {
                    NewsId = n.NewsId,
                    Title = n.Title,
                    Slug = n.Slug,
                    Summary = n.Summary,
                    Content = n.Content,
                    Category = n.Category.Name,
                    Country = n.Country.Name,
                    Author = n.Author.UserName,
                    PublishedAt = n.PublishedAt
                })
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene con paginación.
        /// </summary>
        public async Task<List<NewsDto>> GetPagedAsync(int page, int pageSize)
        {
            return await _db.News
                .Where(n => n.IsPublished)
                .OrderByDescending(n => n.PublishedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Select(n => new NewsDto
                {
                    NewsId = n.NewsId,
                    Title = n.Title,
                    Slug = n.Slug,
                    Summary = n.Summary,
                    Content = n.Content,
                    Category = n.Category.Name,
                    Country = n.Country.Name,
                    Author = n.Author.UserName,
                    PublishedAt = n.PublishedAt
                })
                .ToListAsync();
        }
    }
}
