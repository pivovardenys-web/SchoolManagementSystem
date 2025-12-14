using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services.Interfaces
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAll();
        Student GetById(int id);
        Student Create(Student student);
        void Update(int id, Student student);
        void Delete(int id);
    }
}