using SchoolManagementSystem.Models;
using SchoolManagementSystem.Repositories;
using SchoolManagementSystem.Services.Implementations;

namespace SchoolManagementSystemTests.ServiceTests
{
    public class TeacherServiceTests
    {
        private readonly InMemoryRepository<Teacher> _teacherRepo = new();
        private readonly InMemoryRepository<Subject> _subjectRepo = new();
        private readonly InMemoryRepository<SchoolClass> _classRepo = new();
        private readonly TeacherService _service;

        public TeacherServiceTests()
        {
            _service = new TeacherService(_teacherRepo, _subjectRepo, _classRepo);
        }

        [Fact]
        public void CreateTeacher_WithExistingSubjects_Success()
        {
            var subj1 = _subjectRepo.Create(new Subject { Name = "Математика" });
            var subj2 = _subjectRepo.Create(new Subject { Name = "Фізика" });

            var teacher = _service.Create(new Teacher
            {
                FirstName = "Олександр",
                LastName = "Петров",
                SubjectIds = new List<int> { subj1.Id, subj2.Id }
            });

            Assert.NotNull(teacher);
            Assert.Contains(subj1.Id, teacher.SubjectIds);
            Assert.Contains(subj2.Id, teacher.SubjectIds);

            var updatedSubj1 = _subjectRepo.GetById(subj1.Id);
            var updatedSubj2 = _subjectRepo.GetById(subj2.Id);

            Assert.Contains(teacher.Id, updatedSubj1!.TeacherIds);
            Assert.Contains(teacher.Id, updatedSubj2!.TeacherIds);
        }

        [Fact]
        public void CreateTeacher_WithNonExistentSubject_ThrowsException()
        {
            var ex = Assert.Throws<Exception>(() => _service.Create(new Teacher
            {
                FirstName = "Ірина",
                LastName = "Коваль",
                SubjectIds = new List<int> { 999 }
            }));
            Assert.Equal("Предмет з Id=999 не існує", ex.Message);
        }

        [Fact]
        public void GetAll_ReturnsAllTeachers()
        {
            var t1 = _service.Create(new Teacher { FirstName = "Тарас", LastName = "Шевченко", SubjectIds = new List<int>() });
            var t2 = _service.Create(new Teacher { FirstName = "Леся", LastName = "Українка", SubjectIds = new List<int>() });

            var all = _service.GetAll().ToList();

            Assert.Equal(2, all.Count);
            Assert.Contains(t1, all);
            Assert.Contains(t2, all);
        }

        [Fact]
        public void GetById_ExistingTeacher_ReturnsTeacher()
        {
            var t = _service.Create(new Teacher { FirstName = "Іван", LastName = "Франко", SubjectIds = new List<int>() });

            var result = _service.GetById(t.Id);

            Assert.Equal(t.Id, result.Id);
            Assert.Equal("Іван", result.FirstName);
        }

        [Fact]
        public void GetById_NonExistentTeacher_ThrowsException()
        {
            var ex = Assert.Throws<Exception>(() => _service.GetById(999));
            Assert.Equal("Вчителя не знайдено", ex.Message);
        }

        [Fact]
        public void UpdateTeacher_ExistingTeacher_Success()
        {
            var subj1 = _subjectRepo.Create(new Subject { Name = "Історія" });
            var subj2 = _subjectRepo.Create(new Subject { Name = "Географія" });

            var teacher = _service.Create(new Teacher { FirstName = "Марія", LastName = "Сидоренко", SubjectIds = new List<int> { subj1.Id } });

            var updatedTeacher = new Teacher
            {
                FirstName = "Марія-Марія",
                LastName = teacher.LastName,
                SubjectIds = new List<int> { subj2.Id }
            };

            _service.Update(teacher.Id, updatedTeacher);

            var updated = _service.GetById(teacher.Id);
            var oldSubject = _subjectRepo.GetById(subj1.Id)!;
            var newSubject = _subjectRepo.GetById(subj2.Id)!;

            Assert.Equal("Марія-Марія", updated.FirstName);
            Assert.DoesNotContain(updated.Id, oldSubject.TeacherIds);
            Assert.Contains(updated.Id, newSubject.TeacherIds);
        }

        [Fact]
        public void UpdateTeacher_NonExistentTeacher_ThrowsException()
        {
            var teacher = new Teacher { FirstName = "Олег", LastName = "Петренко", SubjectIds = new List<int>() };
            var ex = Assert.Throws<Exception>(() => _service.Update(999, teacher));
            Assert.Equal("Вчителя не знайдено", ex.Message);
        }

        [Fact]
        public void DeleteTeacher_ExistingTeacher_Success()
        {
            var t = _service.Create(new Teacher { FirstName = "Віктор", LastName = "Климчук", SubjectIds = new List<int>() });

            _service.Delete(t.Id);

            var all = _service.GetAll();
            Assert.DoesNotContain(t, all);
        }

        [Fact]
        public void DeleteTeacher_NonExistentTeacher_ThrowsException()
        {
            var ex = Assert.Throws<Exception>(() => _service.Delete(999));
            Assert.Equal("Вчителя не знайдено", ex.Message);
        }
    }
}