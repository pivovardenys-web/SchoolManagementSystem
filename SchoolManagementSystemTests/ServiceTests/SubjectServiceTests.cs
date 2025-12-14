using SchoolManagementSystem.Models;
using SchoolManagementSystem.Repositories;
using SchoolManagementSystem.Services.Implementations;

namespace SchoolManagementSystemTests.ServiceTests
{
    public class SubjectServiceTests
    {
        private readonly InMemoryRepository<Subject> _subjectRepo = new();
        private readonly InMemoryRepository<Teacher> _teacherRepo = new();
        private readonly SubjectService _service;

        public SubjectServiceTests()
        {
            _service = new SubjectService(_subjectRepo, _teacherRepo);
        }

        [Fact]
        public void CreateSubject_WithExistingTeachers_Success()
        {
            var teacher1 = _teacherRepo.Create(new Teacher { FirstName = "Олексій", LastName = "Петренко" });
            var teacher2 = _teacherRepo.Create(new Teacher { FirstName = "Марія", LastName = "Іваненко" });

            var subject = _service.Create(new Subject
            {
                Name = "Біологія",
                TeacherIds = new List<int> { teacher1.Id, teacher2.Id }
            });

            Assert.NotNull(subject);
            Assert.Contains(teacher1.Id, subject.TeacherIds);
            Assert.Contains(teacher2.Id, subject.TeacherIds);

            var updatedTeacher1 = _teacherRepo.GetById(teacher1.Id);
            var updatedTeacher2 = _teacherRepo.GetById(teacher2.Id);

            Assert.Contains(subject.Id, updatedTeacher1!.SubjectIds);
            Assert.Contains(subject.Id, updatedTeacher2!.SubjectIds);
        }

        [Fact]
        public void CreateSubject_WithNonExistentTeacher_ThrowsException()
        {
            var ex = Assert.Throws<Exception>(() => _service.Create(new Subject
            {
                Name = "Хімія",
                TeacherIds = new List<int> { 999 }
            }));
            Assert.Equal("Вчитель з Id=999 не існує", ex.Message);
        }

        [Fact]
        public void GetAll_ReturnsAllSubjects()
        {
            var teacher = _teacherRepo.Create(new Teacher { FirstName = "Іван", LastName = "Франко" });

            var s1 = _service.Create(new Subject { Name = "Фізика", TeacherIds = new List<int> { teacher.Id } });
            var s2 = _service.Create(new Subject { Name = "Математика", TeacherIds = new List<int> { teacher.Id } });


            var all = _service.GetAll().ToList();

            Assert.Equal(2, all.Count);
            Assert.Contains(s1, all);
            Assert.Contains(s2, all);
        }

        [Fact]
        public void GetById_ExistingSubject_ReturnsSubject()
        {
            var teacher = _teacherRepo.Create(new Teacher { FirstName = "Іван", LastName = "Франко" });

            var s = _service.Create(new Subject { Name = "Історія", TeacherIds = new List<int> { teacher.Id } });

            var result = _service.GetById(s.Id);

            Assert.Equal(s.Id, result.Id);
            Assert.Equal("Історія", result.Name);
        }

        [Fact]
        public void GetById_NonExistentSubject_ThrowsException()
        {
            var ex = Assert.Throws<Exception>(() => _service.GetById(999));
            Assert.Equal("Предмет не знайдено", ex.Message);
        }

        [Fact]
        public void UpdateSubject_ExistingSubject_Success()
        {
            var t1 = _teacherRepo.Create(new Teacher { FirstName = "Іван", LastName = "Франко" });
            var t2 = _teacherRepo.Create(new Teacher { FirstName = "Леся", LastName = "Українка" });

            var subject = _service.Create(new Subject { Name = "Географія", TeacherIds = new List<int> { t1.Id } });

            var updatedSubject = new Subject
            {
                Name = "Географія і Природознавство",
                TeacherIds = new List<int> { t2.Id }
            };

            _service.Update(subject.Id, updatedSubject);

            var updated = _service.GetById(subject.Id);
            var oldTeacher = _teacherRepo.GetById(t1.Id)!;
            var newTeacher = _teacherRepo.GetById(t2.Id)!;

            Assert.Equal("Географія і Природознавство", updated.Name);

            Assert.DoesNotContain(oldTeacher.SubjectIds, sid => sid == subject.Id);

            Assert.Contains(subject.Id, newTeacher.SubjectIds);
        }

        [Fact]
        public void UpdateSubject_NonExistentSubject_ThrowsException()
        {
            var subject = new Subject { Name = "Музичне мистецтво", TeacherIds = new List<int>() };

            var ex = Assert.Throws<Exception>(() => _service.Update(999, subject));
            Assert.Equal("Предмет не знайдено", ex.Message);
        }

        [Fact]
        public void DeleteSubject_ExistingSubject_Success()
        {
            var teacher = _teacherRepo.Create(new Teacher { FirstName = "Іван", LastName = "Франко" });

            var subject = _service.Create(new Subject { Name = "Фізкультура", TeacherIds = new List<int> { teacher.Id } });

            _service.Delete(subject.Id);

            var all = _service.GetAll();
            Assert.DoesNotContain(subject, all);
        }

        [Fact]
        public void DeleteSubject_NonExistentSubject_ThrowsException()
        {
            var ex = Assert.Throws<Exception>(() => _service.Delete(999));
            Assert.Equal("Предмет не знайдено", ex.Message);
        }
    }
}