using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services.Interfaces
{
    public interface ISchoolClassService
    {
        IEnumerable<SchoolClass> GetAll();
        SchoolClass GetById(int id);
        SchoolClass Create(SchoolClass schoolClass);
        void Update(int id, SchoolClass schoolClass);
        void Delete(int id);
    }
}