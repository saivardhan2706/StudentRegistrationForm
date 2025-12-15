using Microsoft.EntityFrameworkCore;
using StudentRegistrationForm.Data;
using StudentRegistrationForm.Models;

namespace StudentRegistrationForm.Repositories
{
    public class StudentRepo : IStudentRepo
    {
        private readonly StudentDbContext _dbContext;

        public StudentRepo(StudentDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task CreateAsync(Student student)
        {
            await _dbContext.Students.AddAsync(student);
             _dbContext.SaveChanges();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _dbContext.Students.FindAsync(id);
            if(student == null)
            {
                return false;
            }

            _dbContext.Students.Remove(student);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _dbContext.Students.ToListAsync();                             
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            return await _dbContext.Students.FindAsync(id);
        }

        public async Task UpdateAsync(Student student)
        {
            _dbContext.Students.Update(student);
            await _dbContext.SaveChangesAsync();
           
        }
    }
}
