using SchoolManagementSystem.Models;
using SchoolManagementSystem.Repositories;
using SchoolManagementSystem.Services.Interfaces;

namespace SchoolManagementSystem.Services.Implementations
{
    public class SubjectService : ISubjectService
    {
        private readonly IRepository<Subject> _subjectRepo;
        private readonly IRepository<Teacher> _teacherRepo;

        public SubjectService(IRepository<Subject> subjectRepo, IRepository<Teacher> teacherRepo)
        {
            _subjectRepo = subjectRepo;
            _teacherRepo = teacherRepo;
        }

        public IEnumerable<Subject> GetAll() => _subjectRepo.GetAll();

        public Subject GetById(int id) => _subjectRepo.GetById(id) ?? throw new Exception("Предмет не знайдено");

        public Subject Create(Subject subject)
        {
            if (subject.TeacherIds == null || !subject.TeacherIds.Any())
                throw new Exception("Предмет повинен мати щонайменше одного викладача");

            foreach (var teacherId in subject.TeacherIds)
                if (_teacherRepo.GetById(teacherId) == null)
                    throw new Exception($"Вчитель з Id={teacherId} не існує");

            var created = _subjectRepo.Create(subject);

            foreach (var teacherId in subject.TeacherIds)
            {
                var teacher = _teacherRepo.GetById(teacherId)!;
                if (!teacher.SubjectIds.Contains(created.Id))
                {
                    teacher.SubjectIds.Add(created.Id);
                    _teacherRepo.Update(teacher);
                }
            }

            return created;
        }

        public void Update(int id, Subject subject)
        {
            var existing = _subjectRepo.GetById(id) ?? throw new Exception("Предмет не знайдено");

            if (subject.TeacherIds == null || !subject.TeacherIds.Any())
                throw new Exception("Предмет повинен мати щонайменше одного викладача");

            foreach (var teacherId in subject.TeacherIds)
                if (_teacherRepo.GetById(teacherId) == null)
                    throw new Exception($"Вчитель з Id={teacherId} не існує");

            foreach (var oldTeacherId in existing.TeacherIds)
            {
                if (!subject.TeacherIds.Contains(oldTeacherId))
                {
                    var teacher = _teacherRepo.GetById(oldTeacherId)!;
                    teacher.SubjectIds.Remove(id);
                    _teacherRepo.Update(teacher);
                }
            }

            foreach (var newTeacherId in subject.TeacherIds)
            {
                var teacher = _teacherRepo.GetById(newTeacherId)!;
                if (!teacher.SubjectIds.Contains(id))
                {
                    teacher.SubjectIds.Add(id);
                    _teacherRepo.Update(teacher);
                }
            }

            subject.Id = id;
            _subjectRepo.Update(subject);
        }

        public void Delete(int id)
        {
            var subject = _subjectRepo.GetById(id) ?? throw new Exception("Предмет не знайдено");

            foreach (var teacherId in subject.TeacherIds)
            {
                var teacher = _teacherRepo.GetById(teacherId)!;
                teacher.SubjectIds.Remove(id);
                _teacherRepo.Update(teacher);
            }

            _subjectRepo.Delete(id);
        }
    }
}