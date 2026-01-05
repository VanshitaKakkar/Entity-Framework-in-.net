using System.ComponentModel.DataAnnotations;

namespace EntityFrameMVC.Models.Entities;

public class Student
{
    [Key]
    public int StudentId { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be 10 digits")]
    public string PhoneNo { get; set; }
    public bool IsSubscribed { get; set; }
}