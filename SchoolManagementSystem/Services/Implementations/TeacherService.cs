using SchoolManagementSystem.Models;
using SchoolManagementSystem.Repositories;
using SchoolManagementSystem.Services.Interfaces;

namespace SchoolManagementSystem.Services.Implementations
{
    public class TeacherService : ITeacherService
    {
        private readonly IRepository<Teacher> _teacherRepo;
        private readonly IRepository<Subject> _subjectRepo;
        private readonly IRepository<SchoolClass> _classRepo;

        public TeacherService(IRepository<Teacher> teacherRepo, IRepository<Subject> subjectRepo, IRepository<SchoolClass> classRepo)
        {
            _teacherRepo = teacherRepo;
            _subjectRepo = subjectRepo;
            _classRepo = classRepo;
        }

        public IEnumerable<Teacher> GetAll() => _teacherRepo.GetAll();

        public Teacher GetById(int id) => _teacherRepo.GetById(id) ?? throw new Exception("Вчителя не знайдено");

        public Teacher Create(Teacher teacher)
        {
            ValidateSubjects(teacher.SubjectIds);

            var created = _teacherRepo.Create(teacher);

            foreach (var subjectId in teacher.SubjectIds)
            {
                var subject = _subjectRepo.GetById(subjectId)!;
                if (!subject.TeacherIds.Contains(created.Id))
                {
                    subject.TeacherIds.Add(created.Id);
                    _subjectRepo.Update(subject);
                }
            }

            return created;
        }

        public void Update(int id, Teacher teacher)
        {
            var existing = _teacherRepo.GetById(id) ?? throw new Exception("Вчителя не знайдено");
            ValidateSubjects(teacher.SubjectIds);

            foreach (var oldSubjectId in existing.SubjectIds)
            {
                if (!teacher.SubjectIds.Contains(oldSubjectId))
                {
                    var subj = _subjectRepo.GetById(oldSubjectId)!;
                    subj.TeacherIds.Remove(id);
                    _subjectRepo.Update(subj);
                }
            }

            foreach (var newSubjectId in teacher.SubjectIds)
            {
                var subj = _subjectRepo.GetById(newSubjectId)!;
                if (!subj.TeacherIds.Contains(id))
                    subj.TeacherIds.Add(id);
                _subjectRepo.Update(subj);
            }

            teacher.Id = id;
            _teacherRepo.Update(teacher);
        }

        public void Delete(int id)
        {
            var teacher = _teacherRepo.GetById(id) ?? throw new Exception("Вчителя не знайдено");

            if (_classRepo.GetAll().Any(c => c.TeacherId == id))
                throw new Exception("Неможливо видалити вчителя, який закріплений за класом");

            if (_subjectRepo.GetAll().Any(s => s.TeacherIds.Contains(id)))
                throw new Exception("Неможливо видалити вчителя, який веде предмети");

            _teacherRepo.Delete(id);
        }

        private void ValidateSubjects(IEnumerable<int> subjectIds)
        {
            foreach (var id in subjectIds)
                if (_subjectRepo.GetById(id) == null)
                    throw new Exception($"Предмет з Id={id} не існує");
        }
    }
}