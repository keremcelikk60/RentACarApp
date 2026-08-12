using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarApp.Data;

namespace RentACarApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // İstatistikleri topla
        ViewBag.TotalCars = await _context.Cars.CountAsync();
        ViewBag.ActiveRentals = await _context.Rentals.CountAsync(r => r.EndDate >= DateTime.Now);
        ViewBag.TotalCustomers = await _context.Customers.CountAsync();

        // Son 5 kiralamayı getir
        var recentRentals = await _context.Rentals
            .Include(r => r.Car)
            .Include(r => r.Customer)
            .OrderByDescending(r => r.StartDate)
            .Take(5)
            .ToListAsync();

        return View(recentRentals);
    }
}
