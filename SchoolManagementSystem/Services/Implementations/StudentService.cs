using SchoolManagementSystem.Models;
using SchoolManagementSystem.Repositories;
using SchoolManagementSystem.Services.Interfaces;

namespace SchoolManagementSystem.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IRepository<Student> _studentRepo;
        private readonly IRepository<SchoolClass> _classRepo;

        public StudentService(IRepository<Student> studentRepo, IRepository<SchoolClass> classRepo)
        {
            _studentRepo = studentRepo;
            _classRepo = classRepo;
        }

        public IEnumerable<Student> GetAll() => _studentRepo.GetAll();

        public Student GetById(int id) => _studentRepo.GetById(id) ?? throw new Exception("Учня не знайдено");

        public Student Create(Student student)
        {
            if (_classRepo.GetById(student.ClassId) == null)
                throw new Exception($"Клас з Id={student.ClassId} не існує");

            return _studentRepo.Create(student);
        }

        public void Update(int id, Student student)
        {
            if (_studentRepo.GetById(id) == null)
                throw new Exception("Учня не знайдено");

            if (_classRepo.GetById(student.ClassId) == null)
                throw new Exception($"Клас з Id={student.ClassId} не існує");

            student.Id = id;
            _studentRepo.Update(student);
        }

        public void Delete(int id)
        {
            var student = _studentRepo.GetById(id) ?? throw new Exception("Учня не знайдено");
            _studentRepo.Delete(id);
        }
    }
}