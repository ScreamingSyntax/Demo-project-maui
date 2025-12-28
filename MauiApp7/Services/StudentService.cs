namespace MauiApp7.Services;
using System.Text.RegularExpressions;
using Models;

public class StudentService : IStudentService
{
    private readonly List<Student> _students = new()
    {
        new Student { Name="Aaryan Jha", Email="aaryan@test.com", Age=23 },
        new Student { Name="Sita Sharma", Email="sita@test.com", Age=21 },
        new Student { Name="Bikash Thapa", Email="bikash@test.com", Age=25 }
    };

    public async Task<List<Student>> GetStudentsAsync()
    {
        await Task.Delay(800); 
        return _students.OrderBy(x => x.Name).ToList();
    }

    public async Task<(bool Success, string Message, Student? Student)> AddStudentAsync(Student student)
    {
        await Task.Delay(800);

        if (string.IsNullOrWhiteSpace(student.Name))
            return (false, "Name is required", null);

        if (student.Age < 16 || student.Age > 100)
            return (false, "Age must be between 16 - 100", null);

        if (!Regex.IsMatch(student.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            return (false, "Invalid email format", null);

        student.Id = Guid.NewGuid();
        student.EnrollmentDate = DateTime.Now;

        _students.Add(student);
        return (true, "Student added successfully", student);
    }
    public async Task<(bool Success, string Message)> DeleteStudentAsync(Guid id)
    {
        await Task.Delay(500);

        var st = _students.FirstOrDefault(x => x.Id == id);
        if (st == null)
            return (false, "Student not found");

        _students.Remove(st);
        return (true, "Student deleted successfully");
    } 
}