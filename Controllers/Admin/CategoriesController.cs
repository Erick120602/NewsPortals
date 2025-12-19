using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsPortal.Data;
using NewsPortal.Models;

[Authorize(Roles = "Administrator")]
public class CategoriesController : Controller
{
    private readonly ApplicationDbContext db;
    public CategoriesController(ApplicationDbContext db) => this.db = db;

    public IActionResult Index() => View(db.Categories.ToList());

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Category category)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
