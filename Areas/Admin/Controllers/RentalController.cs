using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarApp.Data;
using RentACarApp.Models;

namespace RentACarApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class RentalController : Controller
{
    private readonly ApplicationDbContext _context;

    public RentalController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var rentals = await _context.Rentals
            .Include(r => r.Car)
            .Include(r => r.Customer)
            .OrderByDescending(r => r.StartDate)
            .ToListAsync();
            
        return View(rentals);
    }

    [HttpPost]
    public async Task<IActionResult> Approve(int id)
    {
        var rental = await _context.Rentals.FindAsync(id);
        if (rental != null)
        {
            rental.Status = RentalStatus.Approved;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Reject(int id)
    {
        var rental = await _context.Rentals.FindAsync(id);
        if (rental != null)
        {
            rental.Status = RentalStatus.Rejected;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
