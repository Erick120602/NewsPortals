using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NewsPortal.Data;
using NewsPortal.Models;
using Microsoft.EntityFrameworkCore;


[Authorize]
public class NewsAdminController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> userManager;

    public NewsAdminController(ApplicationDbContext db, UserManager<ApplicationUser> um)
    {
        this.db = db;
        userManager = um;
    }

    public IActionResult Index()
    {
        if (User.IsInRole("Administrator"))
            return View(db.News.Include(n => n.Author).ToList());

        var userId = userManager.GetUserId(User);
        return View(db.News.Where(n => n.AuthorId == userId).ToList());
    }
}
