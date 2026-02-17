using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        void Add(Student student);
        List<Student> GetAll();
        Student ValidateLogin(string username, string password);
    }
}
