using SchoolManagementSystem.Models;
using SchoolManagementSystem.Repositories;
using SchoolManagementSystem.Services.Implementations;

namespace SchoolManagementSystemTests.ServiceTests
{
    public class StudentServiceTests
    {
        private readonly InMemoryRepository<Student> _studentRepo = new();
        private readonly InMemoryRepository<SchoolClass> _classRepo = new();
        private readonly StudentService _service;

        public StudentServiceTests()
        {
            _service = new StudentService(_studentRepo, _classRepo);
        }

        [Fact]
        public void CreateStudent_AssignsToExistingClass_Success()
        {
            var schoolClass = _classRepo.Create(new SchoolClass { Name = "1-А", TeacherId = 1 });

            var student = _service.Create(new Student { FirstName = "Денис", LastName = "Півовар", ClassId = schoolClass.Id });

            Assert.NotNull(student);
            Assert.Equal(schoolClass.Id, student.ClassId);
            Assert.Contains(student, _service.GetAll());
        }

        [Fact]
        public void CreateStudent_WithNonExistentClass_ThrowsException()
        {
            var ex = Assert.Throws<Exception>(() => _service.Create(new Student { FirstName = "Антон", LastName = "Ковальчук", ClassId = 999 }));
            Assert.Equal("Клас з Id=999 не існує", ex.Message);
        }

        [Fact]
        public void GetAll_ReturnsAllStudents()
        {
            var c = _classRepo.Create(new SchoolClass { Name = "2-Б", TeacherId = 2 });
            var s1 = _service.Create(new Student { FirstName = "Олег", LastName = "Сидоренко", ClassId = c.Id });
            var s2 = _service.Create(new Student { FirstName = "Анна", LastName = "Коваль", ClassId = c.Id });

            var all = _service.GetAll().ToList();

            Assert.Equal(2, all.Count);
            Assert.Contains(s1, all);
            Assert.Contains(s2, all);
        }

        [Fact]
        public void GetById_ExistingStudent_ReturnsStudent()
        {
            var c = _classRepo.Create(new SchoolClass { Name = "1-В", TeacherId = 3 });
            var s = _service.Create(new Student { FirstName = "Тарас", LastName = "Шевченко", ClassId = c.Id });

            var result = _service.GetById(s.Id);

            Assert.Equal(s.Id, result.Id);
            Assert.Equal("Тарас", result.FirstName);
        }

        [Fact]
        public void GetById_NonExistentStudent_ThrowsException()
        {
            var ex = Assert.Throws<Exception>(() => _service.GetById(999));
            Assert.Equal("Учня не знайдено", ex.Message);
        }

        [Fact]
        public void UpdateStudent_ExistingStudent_Success()
        {
            var c1 = _classRepo.Create(new SchoolClass { Name = "3-Б", TeacherId = 1 });
            var c2 = _classRepo.Create(new SchoolClass { Name = "3-В", TeacherId = 2 });
            var s = _service.Create(new Student { FirstName = "Леся", LastName = "Українка", ClassId = c1.Id });

            s.FirstName = "Олександра";
            s.ClassId = c2.Id;
            _service.Update(s.Id, s);

            var updated = _service.GetById(s.Id);
            Assert.Equal("Олександра", updated.FirstName);
            Assert.Equal(c2.Id, updated.ClassId);
        }

        [Fact]
        public void UpdateStudent_NonExistentStudent_ThrowsException()
        {
            var c = _classRepo.Create(new SchoolClass { Name = "2-А", TeacherId = 3 });
            var student = new Student { FirstName = "Ігор", LastName = "Климчук", ClassId = c.Id };

            var ex = Assert.Throws<Exception>(() => _service.Update(999, student));
            Assert.Equal("Учня не знайдено", ex.Message);
        }

        [Fact]
        public void DeleteStudent_ExistingStudent_Success()
        {
            var c = _classRepo.Create(new SchoolClass { Name = "2-Б", TeacherId = 4 });
            var s = _service.Create(new Student { FirstName = "Віктор", LastName = "Легеза", ClassId = c.Id });

            _service.Delete(s.Id);

            var all = _service.GetAll();
            Assert.DoesNotContain(s, all);
        }

        [Fact]
        public void DeleteStudent_NonExistentStudent_ThrowsException()
        {
            var ex = Assert.Throws<Exception>(() => _service.Delete(999));
            Assert.Equal("Учня не знайдено", ex.Message);
        }
    }
}