using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EntityFrameMVC.Models;
using EntityFrameMVC.Models.Entities;
using Newtonsoft.Json;

namespace EntityFrameMVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Std()
    {
        Student student = new Student()
        {
            Email = "vanshita@gmail.com",
            Name = "Vanshita",
            IsSubscribed = true
        };
        var json = JsonConvert.SerializeObject(student);
        return Json(student);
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