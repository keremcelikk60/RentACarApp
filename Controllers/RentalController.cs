using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarApp.Data;
using RentACarApp.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace RentACarApp.Controllers;

public class RentalController : Controller
{
    private readonly ApplicationDbContext _context;

    public RentalController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Rental/Create/5
    public async Task<IActionResult> Create(int? carId, DateTime? startDate, DateTime? endDate)
    {
        if (carId == null)
        {
            return NotFound();
        }

        var car = await _context.Cars.Include(c => c.Category).FirstOrDefaultAsync(c => c.Id == carId);
        if (car == null || !car.IsAvailable)
        {
            return NotFound("Araç bulunamadı veya kiralamaya uygun değil.");
        }

        // ViewBag.Car = car;
        ViewBag.Car = car;
        
        var rental = new Rental
        {
            CarId = car.Id,
            StartDate = startDate ?? DateTime.Now.AddDays(1),
            EndDate = endDate ?? DateTime.Now.AddDays(3)
        };

        return View(rental);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CarId,StartDate,EndDate")] Rental rental)
    {
        var car = await _context.Cars.FindAsync(rental.CarId);
        if (car == null || !car.IsAvailable)
        {
            return NotFound();
        }

        if (rental.EndDate <= rental.StartDate)
        {
            ModelState.AddModelError("EndDate", "Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
        }
        else
        {
            var isOverlap = await _context.Rentals.AnyAsync(r => 
                r.CarId == rental.CarId && 
                r.Status != RentalStatus.Rejected &&
                (
                    (rental.StartDate >= r.StartDate && rental.StartDate < r.EndDate) ||
                    (rental.EndDate > r.StartDate && rental.EndDate <= r.EndDate) ||
                    (rental.StartDate <= r.StartDate && rental.EndDate >= r.EndDate)
                )
            );

            if (isOverlap)
            {
                ModelState.AddModelError("", "Seçtiğiniz tarihlerde bu araç kiralanamaz.");
            }
        }

        if (ModelState.IsValid)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.AppUserId == userId);
            if (customer == null)
            {
                customer = new Customer
                {
                    AppUserId = userId,
                    FirstName = User.Identity?.Name ?? "Misafir",
                    LastName = "Kullanıcı",
                    PhoneNumber = "Belirtilmedi",
                    LicenseNumber = "Belirtilmedi"
                };
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
            }

            rental.CustomerId = customer.Id;
            
            var days = (rental.EndDate - rental.StartDate).Days;
            if (days < 1) days = 1;
            rental.TotalPrice = days * car.DailyPrice;

            _context.Add(rental);
            await _context.SaveChangesAsync();
            
            return RedirectToAction(nameof(Success));
        }

        ViewBag.Car = car;
        return View(rental);
    }

    public IActionResult Success()
    {
        return View();
    }
}
