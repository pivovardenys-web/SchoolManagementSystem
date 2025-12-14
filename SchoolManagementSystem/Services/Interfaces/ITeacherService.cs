using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services.Interfaces
{
    public interface ITeacherService
    {
        IEnumerable<Teacher> GetAll();
        Teacher GetById(int id);
        Teacher Create(Teacher teacher);
        void Update(int id, Teacher teacher);
        void Delete(int id);
    }
}