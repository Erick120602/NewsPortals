using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NewsPortal.Models;

[Authorize(Roles = "Administrator")]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly RoleManager<IdentityRole> roleManager;

    public UsersController(UserManager<ApplicationUser> um, RoleManager<IdentityRole> rm)
    {
        userManager = um;
        roleManager = rm;
    }

    public IActionResult Index() => View(userManager.Users.ToList());
}
