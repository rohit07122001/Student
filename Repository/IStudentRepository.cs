using CRUD2.Models;

namespace CRUD2.Repository
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync();
        Task<Student> GetByIdAsync(int id);
        Task AddAsync(Student employee);
        Task <int> UpdateAsync(Student employee);
        Task DeleteAsync(int id);
    }
}
