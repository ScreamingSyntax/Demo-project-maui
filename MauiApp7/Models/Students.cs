namespace MauiApp7.Models;


public class Student
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
    public DateTime EnrollmentDate { get; set; } = DateTime.Now;
}