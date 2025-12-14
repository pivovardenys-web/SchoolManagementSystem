using SchoolManagementSystem.Models;
using SchoolManagementSystem.Repositories;
using SchoolManagementSystem.Services.Interfaces;

namespace SchoolManagementSystem.Services.Implementations
{
    public class SchoolClassService : ISchoolClassService
    {
        private readonly IRepository<SchoolClass> _classRepo;
        private readonly IRepository<Teacher> _teacherRepo;
        private readonly IRepository<Student> _studentRepo;

        public SchoolClassService(
            IRepository<SchoolClass> classRepo,
            IRepository<Teacher> teacherRepo,
            IRepository<Student> studentRepo)
        {
            _classRepo = classRepo;
            _teacherRepo = teacherRepo;
            _studentRepo = studentRepo;
        }

        public IEnumerable<SchoolClass> GetAll() => _classRepo.GetAll();

        public SchoolClass GetById(int id) =>
            _classRepo.GetById(id) ?? throw new Exception("Клас не знайдено");

        public SchoolClass Create(SchoolClass schoolClass)
        {
            if (_teacherRepo.GetById(schoolClass.TeacherId) == null)
                throw new Exception($"Вчитель з Id={schoolClass.TeacherId} не існує");

            if (_classRepo.GetAll().Any(c => c.TeacherId == schoolClass.TeacherId))
                throw new Exception("Вчитель вже закріплений за іншим класом");

            return _classRepo.Create(schoolClass);
        }

        public void Update(int id, SchoolClass schoolClass)
        {
            var existing = _classRepo.GetById(id) ?? throw new Exception("Клас не знайдено");

            var teacher = _teacherRepo.GetById(schoolClass.TeacherId)
                ?? throw new Exception($"Вчитель з Id={schoolClass.TeacherId} не існує");

            if (_classRepo.GetAll().Any(c => c.TeacherId == schoolClass.TeacherId && c.Id != id))
                throw new Exception("Вчитель вже закріплений за іншим класом");

            schoolClass.Id = id;
            _classRepo.Update(schoolClass);
        }

        public void Delete(int id)
        {
            var schoolClass = _classRepo.GetById(id) ?? throw new Exception("Клас не знайдено");

            if (_studentRepo.GetAll().Any(s => s.ClassId == id))
                throw new Exception("Неможливо видалити клас, у якому навчаються студенти");

            _classRepo.Delete(id);
        }
    }
}