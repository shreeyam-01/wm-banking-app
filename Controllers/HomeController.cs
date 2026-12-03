using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WmBankingApp.Models;
using WmBankingApp.Services;

namespace WmBankingApp.Controllers;

public class HomeController : Controller
{
    private readonly IBankingService _bankingService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IBankingService bankingService, ILogger<HomeController> logger)
    {
        _bankingService = bankingService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _bankingService.GetActiveProductsAsync();
        return View(products);
    }

    public IActionResult Security()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
