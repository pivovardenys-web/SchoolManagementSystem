using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services.Interfaces
{
    public interface ISubjectService
    {
        IEnumerable<Subject> GetAll();
        Subject GetById(int id);
        Subject Create(Subject subject);
        void Update(int id, Subject subject);
        void Delete(int id);
    }
}