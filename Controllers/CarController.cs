using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarApp.Data;

namespace RentACarApp.Controllers;

public class CarController : Controller
{
    private readonly ApplicationDbContext _context;

    public CarController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? categoryId, string? fuelType, string? transmission, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.Cars.Include(c => c.Category).AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(c => c.CategoryId == categoryId.Value);
        }
        if (!string.IsNullOrEmpty(fuelType))
        {
            query = query.Where(c => c.FuelType == fuelType);
        }
        if (!string.IsNullOrEmpty(transmission))
        {
            query = query.Where(c => c.Transmission == transmission);
        }

        if (startDate.HasValue && endDate.HasValue && endDate > startDate)
        {
            // Find cars that DO NOT have an overlapping rental
            query = query.Where(c => !_context.Rentals.Any(r =>
                r.CarId == c.Id &&
                r.Status != RentACarApp.Models.RentalStatus.Rejected &&
                (
                    (startDate.Value >= r.StartDate && startDate.Value < r.EndDate) ||
                    (endDate.Value > r.StartDate && endDate.Value <= r.EndDate) ||
                    (startDate.Value <= r.StartDate && endDate.Value >= r.EndDate)
                )
            ));
            
            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
        }

        ViewBag.Categories = await _context.Categories.ToListAsync();
        
        var cars = await query.ToListAsync();
        return View(cars);
    }

    public async Task<IActionResult> Details(int id, string? startDate, string? endDate)
    {
        var car = await _context.Cars.Include(c => c.Category).FirstOrDefaultAsync(c => c.Id == id);
        if (car == null)
        {
            return NotFound();
        }
        
        ViewBag.StartDate = startDate;
        ViewBag.EndDate = endDate;
        
        return View(car);
    }
}
