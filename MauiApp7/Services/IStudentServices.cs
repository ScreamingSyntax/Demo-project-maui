namespace MauiApp7.Services;
using Models;

public interface IStudentService
{
    Task<List<Student>> GetStudentsAsync();
    Task<(bool Success, string Message, Student? Student)> AddStudentAsync(Student student);
    Task<(bool Success, string Message)> DeleteStudentAsync(Guid id);
}
