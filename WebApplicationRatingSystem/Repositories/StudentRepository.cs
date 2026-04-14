using WebApplicationRatingSystem.Models;

namespace WebApplicationRatingSystem.Repositories
{
    public interface IStudentRepository
    {
        List<Student> GetAll();
        Student? GetById(int id);
        void Add(Student student);
        void Update(Student student);
        void ToggleStatus(int id);
    }

    public class StudentRepository : IStudentRepository
    {
        private static List<Student> _students = new List<Student>();
        private static int _nextId = 1;

        public List<Student> GetAll()
        {
            return _students;
        }

        public Student? GetById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public void Add(Student student)
        {
            student.Id = _nextId++;
            _students.Add(student);
        }

        public void Update(Student student)
        {
            var existing = GetById(student.Id);
            if (existing != null)
            {
                existing.FullName = student.FullName;
                existing.Subject = student.Subject;
                existing.CurrentScore = student.CurrentScore;
                existing.RatingScore = student.RatingScore;
            }
        }

        public void ToggleStatus(int id)
        {
            var student = GetById(id);
            if (student != null)
            {
                student.IsPassed = !student.IsPassed;
            }
        }
    }
}