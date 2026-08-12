using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RentACarApp.Models;

namespace RentACarApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    
    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Contact([Bind("FullName,Email,Message")] ContactMessage contactMessage, [FromServices] RentACarApp.Data.ApplicationDbContext context)
    {
        if (ModelState.IsValid)
        {
            context.ContactMessages.Add(contactMessage);
            await context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Mesajınız başarıyla iletildi. En kısa sürede size dönüş yapacağız.";
            return RedirectToAction(nameof(Contact));
        }
        return View(contactMessage);
    }

    public IActionResult Terms()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
