namespace RentACarApp.Models;

public class Car
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public decimal DailyPrice { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    
    // Yeni eklenen detaylar
    public string FuelType { get; set; } = "Benzin";
    public string Transmission { get; set; } = "Otomatik";

    public bool IsAvailable { get; set; } = true;

    // Foreign Key
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
