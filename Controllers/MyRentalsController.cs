using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarApp.Data;
using System.Security.Claims;

namespace RentACarApp.Controllers;

[Authorize]
public class MyRentalsController : Controller
{
    private readonly ApplicationDbContext _context;

    public MyRentalsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        var rentals = await _context.Rentals
            .Include(r => r.Car)
            .Include(r => r.Customer)
            .Where(r => r.Customer.AppUserId == userId)
            .OrderByDescending(r => r.StartDate)
            .ToListAsync();

        return View(rentals);
    }
}
