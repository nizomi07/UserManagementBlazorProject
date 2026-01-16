namespace UserManagementBlazorProject.Models;

public class User : BaseModel
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Gender { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime BirthDate { get; set; }
    
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
}