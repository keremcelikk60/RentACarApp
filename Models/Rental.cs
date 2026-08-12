namespace RentACarApp.Models;

public class Rental
{
    public int Id { get; set; }
    
    public int CarId { get; set; }
    public Car? Car { get; set; }
    
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalPrice { get; set; }
    
    public RentalStatus Status { get; set; } = RentalStatus.Pending;
}

public enum RentalStatus
{
    Pending = 0,    // Bekliyor
    Approved = 1,   // Onaylandı
    Rejected = 2,   // Reddedildi
    Completed = 3   // Tamamlandı
}
