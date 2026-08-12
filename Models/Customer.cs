namespace RentACarApp.Models;

public class Customer
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    
    // Bağlı olduğu kullanıcı hesabının ID'si (Identity)
    public string? AppUserId { get; set; }
}
