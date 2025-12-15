using StudentRegistrationForm.Models;

namespace StudentRegistrationForm.Repositories
{
    public interface IStudentRepo
    {
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student> GetByIdAsync(int id);
        Task CreateAsync(Student student);

        Task UpdateAsync(Student student);

        Task<bool> DeleteAsync(int id);
    }
}
