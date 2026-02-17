using SchoolManagementSystem.Models;
using SchoolManagementSystem.Repositories.Interfaces;

namespace SchoolManagementSystem.Repositories.Implementations
{
    public class StudentRepository : IStudentRepository
    {
        private static List<Student> _students = new();
        private static int _counter = 1;

        public void Add(Student student)
        {
            student.StudentId = _counter++; 
            _students.Add(student);
        }

        public List<Student> GetAll()
        {
            return _students;
        }

        public Student ValidateLogin(string username, string password)
        {
            return _students.FirstOrDefault(x =>
                x.Username == username && x.Password == password);
        }
    }
}
