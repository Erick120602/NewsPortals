using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsPortal.Data;
using NewsPortal.Models;

namespace NewsPortal.Controllers
{
    public class NewsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTADO DE NOTICIAS
        public IActionResult Index()
        {
            var news = _context.News
                .Include(n => n.Category)
                .Include(n => n.Country)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

            return View(news);
        }

        // GET: /News/Details/5
        public IActionResult Details(int id)
        {
            var news = _context.News
                .Include(n => n.Category)
                .Include(n => n.Country)
                .FirstOrDefault(n => n.NewsId == id);

            if (news == null)
                return NotFound();

            return View(news);
        }

        // GET: /News/Create
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Countries = _context.Countries.ToList();

            return View();
        }

        // POST: /News/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(News news)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                ViewBag.Countries = _context.Countries.ToList();
                return View(news);
            }

            news.CreatedAt = DateTime.Now;

            _context.News.Add(news);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
