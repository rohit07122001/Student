using CRUD2.Models;

namespace CRUD2.Services
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllStudent();
        Task<Student> GetStudentById(int id);
        Task<Student> AddStudent(Student employee);
        Task<int> UpdateStudent(Student employee);
        Task  DeleteStudent(int id);
    }
}
