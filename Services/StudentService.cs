using CRUD2.Models;
using CRUD2.Repository;

namespace CRUD2.Services
{

    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Student>> GetAllStudent()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Student> GetStudentById(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Student> AddStudent(Student student)
        {
            await _repository.AddAsync(student);
            return student;
        }

        public async Task<int> UpdateStudent(Student student)
        {
            var result = await _repository.UpdateAsync(student);
            return result;
        }

        
        public async Task DeleteStudent(int id)
        {
            await _repository.DeleteAsync(id);
        }

      

       
    }

}
