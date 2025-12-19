using Microsoft.AspNetCore.Mvc;
using NewsPortal.Services;

public class HomeController : Controller
{
    private readonly NewsQueryService _newsService;

    public HomeController(NewsQueryService newsService)
    {
        _newsService = newsService;
    }

    public async Task<IActionResult> Index()
    {
        var allNews = await _newsService.GetAllPublishedAsync();
        return View(allNews);
    }

    // ? Aquí va la lógica de filtros:
    public async Task<IActionResult> ByCountry(int id)
    {
        var list = await _newsService.GetByCountryAsync(id);
        return View(list);
    }

    public async Task<IActionResult> ByCategory(int id)
    {
        var list = await _newsService.GetByCategoryAsync(id);
        return View(list);
    }

    public async Task<IActionResult> Search(string term)
    {
        var list = await _newsService.SearchAsync(term);
        return View(list);
    }
}
