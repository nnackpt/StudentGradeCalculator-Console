using StudentGradeCalculator.Models;
using StudentGradeCalculator.Services;

namespace StudentGradeCalculator.Managers
{
    public class StudentManager
    {
        private List<Student> _students;
        private readonly FileService _fileService;

        public StudentManager()
        {
            _fileService = new FileService();
            _students = _fileService.LoadStudents();
        }

        public bool AddStudent(string studentId, string name, double assignmentScore, double examScore)
        {
            if (_students.Any(s => s.StudentId == studentId))
            {
                return false;
            }

            var student = new Student
            {
                StudentId = studentId,
                Name = name,
                AssignmentScore = assignmentScore,
                ExamScore = examScore
            };
            _students.Add(student);
            _fileService.SaveStudents(_students);
            return true;
        }

        public bool UpdateStudent(Student updatedStudent)
        {
            var student = _students.FirstOrDefault(s => s.StudentId == updatedStudent.StudentId);
            if (student == null)
            {
                return false;
            }

            student.Name = updatedStudent.Name;
            student.AssignmentScore = updatedStudent.AssignmentScore;
            student.ExamScore = updatedStudent.ExamScore;

            _fileService.SaveStudents(_students);
            return true;
        }

        public bool DeleteStudent(string studentId)
        {
            var student = _students.FirstOrDefault(s => s.StudentId == studentId);
            if (student == null)
            {
                return false;
            }

            _students.Remove(student);
            _fileService.SaveStudents(_students);
            return true;
        }

        public Student GetStudentById(string studentId)
        {
            return _students.FirstOrDefault(s => s.StudentId == studentId);
        }

        public List<Student> SearchStudents(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<Student>();
            }

            keyword = keyword.ToLower();
            return _students.Where(s =>
                s.StudentId.ToLower().Contains(keyword) ||
                s.Name.ToLower().Contains(keyword)
            ).ToList();
        }

        public List<Student> GetAllStudents()
        {
            return _students.OrderBy(s => s.StudentId).ToList();
        }

        public Student GetTopStudent()
        {
            return _students.OrderByDescending(s => s.TotalScore).FirstOrDefault();
        }

        public Dictionary<string, double> GetStatistics()
        {
            var stats = new Dictionary<string, double>
            {
                ["TotalStudents"] = _students.Count,
                ["AverageScore"] = _students.Any() ? _students.Average(s => s.TotalScore) : 0,
                ["HighestScore"] = _students.Any() ? _students.Max(s => s.TotalScore) : 0,
                ["LowestScore"] = _students.Any() ? _students.Min(s => s.TotalScore) : 0,
                ["GradeA"] = _students.Count(s => s.Grade == "A"),
                ["GradeBPlus"] = _students.Count(s => s.Grade == "B+"),
                ["GradeB"] = _students.Count(s => s.Grade == "B"),
                ["GradeCPlus"] = _students.Count(s => s.Grade == "C+"),
                ["GradeC"] = _students.Count(s => s.Grade == "C"),
                ["GradeDPlus"] = _students.Count(s => s.Grade == "D+"),
                ["GradeD"] = _students.Count(s => s.Grade == "D"),
                ["GradeF"] = _students.Count(s => s.Grade == "F"),
            };

            return stats;
        }

        public List<Student> GetStudentsByGrade(string grade)
        {
            return _students.Where(s => s.Grade == grade).ToList();
        }

        public void RefreshData()
        {
            _students = _fileService.LoadStudents();
        }

        public bool BackupData()
        {
            return _fileService.CreateBackup();
        }
    }
}