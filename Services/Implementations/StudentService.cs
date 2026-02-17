using SchoolManagementSystem.Models;
using SchoolManagementSystem.Repositories.Interfaces;
using SchoolManagementSystem.Services.Interfaces;

namespace SchoolManagementSystem.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public void Register(Student student)
        {
            _repo.Add(student);
        }

        public List<Student> GetStudents()
        {
            return _repo.GetAll();
        }

        public Student Login(string username, string password)
        {
            return _repo.ValidateLogin(username, password);
        }
    }
}
