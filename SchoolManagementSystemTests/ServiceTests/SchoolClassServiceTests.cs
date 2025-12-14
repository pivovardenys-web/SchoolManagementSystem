using SchoolManagementSystem.Models;
using SchoolManagementSystem.Repositories;
using SchoolManagementSystem.Services.Implementations;

namespace SchoolManagementSystemTests.ServiceTests
{
    public class SchoolClassServiceTests
    {
        private readonly InMemoryRepository<SchoolClass> _classRepo = new();
        private readonly InMemoryRepository<Teacher> _teacherRepo = new();
        private readonly InMemoryRepository<Student> _studentRepo = new();
        private readonly SchoolClassService _service;

        public SchoolClassServiceTests()
        {
            _service = new SchoolClassService(_classRepo, _teacherRepo, _studentRepo);
        }

        [Fact]
        public void CreateClass_WithAvailableTeacher_Success()
        {
            var teacher = _teacherRepo.Create(new Teacher { FirstName = "Олександр", LastName = "Петров" });

            var schoolClass = _service.Create(new SchoolClass { Name = "4-А", TeacherId = teacher.Id });

            Assert.NotNull(schoolClass);
            Assert.Equal(teacher.Id, schoolClass.TeacherId);
            Assert.Contains(schoolClass, _service.GetAll());
        }

        [Fact]
        public void CreateClass_WithTeacherAlreadyAssigned_ThrowsException()
        {
            var teacher = _teacherRepo.Create(new Teacher { FirstName = "Марія", LastName = "Коваль" });
            _service.Create(new SchoolClass { Name = "2-Б", TeacherId = teacher.Id });

            var ex = Assert.Throws<Exception>(() => _service.Create(new SchoolClass { Name = "3-В", TeacherId = teacher.Id }));
            Assert.Equal("Вчитель вже закріплений за іншим класом", ex.Message);
        }

        [Fact]
        public void GetAll_ReturnsAllClasses()
        {
            var t1 = _teacherRepo.Create(new Teacher { FirstName = "Тарас", LastName = "Шевченко" });
            var t2 = _teacherRepo.Create(new Teacher { FirstName = "Леся", LastName = "Українка" });

            var c1 = _service.Create(new SchoolClass { Name = "1-Б", TeacherId = t1.Id });
            var c2 = _service.Create(new SchoolClass { Name = "2-В", TeacherId = t2.Id });

            var all = _service.GetAll().ToList();

            Assert.Equal(2, all.Count);
            Assert.Contains(c1, all);
            Assert.Contains(c2, all);
        }

        [Fact]
        public void GetById_ExistingClass_ReturnsClass()
        {
            var t = _teacherRepo.Create(new Teacher { FirstName = "Іван", LastName = "Франко" });
            var c = _service.Create(new SchoolClass { Name = "4-А", TeacherId = t.Id });

            var result = _service.GetById(c.Id);

            Assert.Equal(c.Id, result.Id);
            Assert.Equal("4-А", result.Name);
        }

        [Fact]
        public void GetById_NonExistentClass_ThrowsException()
        {
            var ex = Assert.Throws<Exception>(() => _service.GetById(999));
            Assert.Equal("Клас не знайдено", ex.Message);
        }

        [Fact]
        public void UpdateClass_ExistingClass_Success()
        {
            var t1 = _teacherRepo.Create(new Teacher { FirstName = "Марія", LastName = "Сидоренко" });
            var t2 = _teacherRepo.Create(new Teacher { FirstName = "Олег", LastName = "Петренко" });

            var c = _service.Create(new SchoolClass { Name = "3-А", TeacherId = t1.Id });

            c.Name = "3-А-Новий";
            c.TeacherId = t2.Id;
            _service.Update(c.Id, c);

            var updated = _service.GetById(c.Id);
            Assert.Equal("3-А-Новий", updated.Name);
            Assert.Equal(t2.Id, updated.TeacherId);
        }

        [Fact]
        public void UpdateClass_NonExistentClass_ThrowsException()
        {
            var teacher = _teacherRepo.Create(new Teacher { FirstName = "Віктор", LastName = "Климчук" });
            var c = new SchoolClass { Name = "4-Б", TeacherId = teacher.Id };

            var ex = Assert.Throws<Exception>(() => _service.Update(999, c));
            Assert.Equal("Клас не знайдено", ex.Message);
        }

        [Fact]
        public void DeleteClass_ExistingClass_Success()
        {
            var teacher = _teacherRepo.Create(new Teacher { FirstName = "Ірина", LastName = "Петрівна" });
            var c = _service.Create(new SchoolClass { Name = "1-Б", TeacherId = teacher.Id });

            _service.Delete(c.Id);

            var all = _service.GetAll();
            Assert.DoesNotContain(c, all);
        }

        [Fact]
        public void DeleteClass_WithStudents_ThrowsException()
        {
            var teacher = _teacherRepo.Create(new Teacher { FirstName = "Андрій", LastName = "Коваль" });
            var c = _service.Create(new SchoolClass { Name = "2-В", TeacherId = teacher.Id });
            _studentRepo.Create(new Student { FirstName = "Олег", LastName = "Сидоренко", ClassId = c.Id });

            var ex = Assert.Throws<Exception>(() => _service.Delete(c.Id));
            Assert.Equal("Неможливо видалити клас, у якому навчаються студенти", ex.Message);
        }
    }
}