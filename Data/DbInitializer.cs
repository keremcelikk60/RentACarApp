using Microsoft.AspNetCore.Identity;
using RentACarApp.Models;
using System.Linq;

namespace RentACarApp.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        context.Database.EnsureCreated();

        // 1. Rolleri oluştur
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }
        if (!await roleManager.RoleExistsAsync("User"))
        {
            await roleManager.CreateAsync(new IdentityRole("User"));
        }

        // 2. Admin kullanıcısını oluştur
        var adminEmail = "admin@rentacarapp.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(adminUser, "admin123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Kategoriler varsa veritabanı zaten tohumlanmıştır
        if (context.Categories.Any())
        {
            return;
        }

        var categories = new Category[]
        {
            new Category { Name = "Ekonomik" },
            new Category { Name = "Orta Sınıf" },
            new Category { Name = "SUV" },
            new Category { Name = "Lüks" },
            new Category { Name = "Ticari" }
        };
        context.Categories.AddRange(categories);
        context.SaveChanges();

        var cars = new Car[]
        {
            // Ekonomik Araçlar
            new Car { Brand = "Hyundai", Model = "i20", Year = 2023, DailyPrice = 900, IsAvailable = true, LicensePlate = "34 ABC 123", CategoryId = categories[0].Id, ImageUrl = "https://images.unsplash.com/photo-1619682817481-e994891cb1b4?auto=format&fit=crop&w=800&q=80", FuelType = "Benzin", Transmission = "Manuel" },
            new Car { Brand = "Renault", Model = "Clio", Year = 2024, DailyPrice = 950, IsAvailable = true, LicensePlate = "35 XYZ 456", CategoryId = categories[0].Id, ImageUrl = "https://images.unsplash.com/photo-1541899481282-d53bffe3c35d?auto=format&fit=crop&w=800&q=80", FuelType = "Benzin", Transmission = "Manuel" },
            
            // Orta Sınıf (Sedan)
            new Car { Brand = "Fiat", Model = "Egea", Year = 2024, DailyPrice = 1100, IsAvailable = true, LicensePlate = "06 DEF 789", CategoryId = categories[1].Id, ImageUrl = "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?auto=format&fit=crop&w=800&q=80", FuelType = "Dizel", Transmission = "Manuel" },
            new Car { Brand = "Renault", Model = "Megane", Year = 2023, DailyPrice = 1300, IsAvailable = true, LicensePlate = "07 GHI 012", CategoryId = categories[1].Id, ImageUrl = "https://images.unsplash.com/photo-1550355291-bbee04a92027?auto=format&fit=crop&w=800&q=80", FuelType = "Dizel", Transmission = "Otomatik" },
            new Car { Brand = "Toyota", Model = "Corolla", Year = 2023, DailyPrice = 1400, IsAvailable = true, LicensePlate = "16 JKL 345", CategoryId = categories[1].Id, ImageUrl = "https://images.unsplash.com/photo-1629897048514-3dd741427181?auto=format&fit=crop&w=800&q=80", FuelType = "Hibrit", Transmission = "Otomatik" },
            new Car { Brand = "Volkswagen", Model = "Passat", Year = 2022, DailyPrice = 1800, IsAvailable = true, LicensePlate = "41 MNO 678", CategoryId = categories[1].Id, ImageUrl = "https://images.unsplash.com/photo-1610647752706-3bb12232b3ab?auto=format&fit=crop&w=800&q=80", FuelType = "Dizel", Transmission = "Otomatik" },

            // SUV
            new Car { Brand = "Dacia", Model = "Duster", Year = 2023, DailyPrice = 1500, IsAvailable = true, LicensePlate = "34 PQR 901", CategoryId = categories[2].Id, ImageUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&w=800&q=80", FuelType = "Dizel", Transmission = "Manuel" },
            new Car { Brand = "Peugeot", Model = "3008", Year = 2024, DailyPrice = 2100, IsAvailable = true, LicensePlate = "35 STU 234", CategoryId = categories[2].Id, ImageUrl = "https://images.unsplash.com/photo-1563720225384-9c0f1090f01f?auto=format&fit=crop&w=800&q=80", FuelType = "Dizel", Transmission = "Yarı Otomatik" },

            // Lüks Araçlar
            new Car { Brand = "Mercedes-Benz", Model = "C200", Year = 2024, DailyPrice = 3500, IsAvailable = true, LicensePlate = "06 VWX 567", CategoryId = categories[3].Id, ImageUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=800&q=80", FuelType = "Benzin", Transmission = "Otomatik" },
            new Car { Brand = "BMW", Model = "520i", Year = 2023, DailyPrice = 3800, IsAvailable = true, LicensePlate = "34 YZA 890", CategoryId = categories[3].Id, ImageUrl = "https://images.unsplash.com/photo-1555215695-3004980ad54e?auto=format&fit=crop&w=800&q=80", FuelType = "Benzin", Transmission = "Otomatik" }
        };
        context.Cars.AddRange(cars);
        context.SaveChanges();
    }
}
