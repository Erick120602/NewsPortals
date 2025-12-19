using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsPortal.Data;
using NewsPortal.Models;

[Authorize(Roles = "Administrator")]
public class CountriesController : Controller
{
    private readonly ApplicationDbContext db;
    public CountriesController(ApplicationDbContext db) => this.db = db;

    public IActionResult Index() => View(db.Countries.ToList());

    [HttpPost]
    public async Task<IActionResult> Create(Country country)
    {
        db.Countries.Add(country);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
