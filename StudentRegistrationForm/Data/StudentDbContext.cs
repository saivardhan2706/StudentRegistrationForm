using Microsoft.EntityFrameworkCore;
using StudentRegistrationForm.Models;

namespace StudentRegistrationForm.Data
{
    public class StudentDbContext:DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options):base(options) 
        {
            
        }

        public DbSet<Student> Students { get; set; }
    }
}
