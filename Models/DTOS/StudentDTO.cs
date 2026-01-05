namespace EntityFrameMVC.Models.DTOS;

public class StudentDTO
{
    public int StudentId { get; set; }
    public string StudentName { get; set; }
    public string Email { get; set; }
    public string PhoneNo { get; set; }
    public bool IsSubscribed { get; set; }
}