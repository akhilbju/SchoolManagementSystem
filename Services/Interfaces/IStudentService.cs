using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services.Interfaces
{
    public interface IStudentService
    {
        void Register(Student student);
        List<Student> GetStudents();
        Student Login(string username, string password);
    }
}
