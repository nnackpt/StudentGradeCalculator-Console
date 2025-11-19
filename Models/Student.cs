using StudentGradeCalculator.Services;

namespace StudentGradeCalculator.Models
{
    public class Student
    {
        public required string StudentId { get; set; }
        public required string Name { get; set; }
        public double AssignmentScore { get; set; }
        public double ExamScore { get; set; }
        public double TotalScore => AssignmentScore + ExamScore;

        public string Grade => GradeService.CalculateGrade(TotalScore);

        public Student()
        {
            
        }

        public Student(string studentId, string name, double assignmentScore, double examScore)
        {
            StudentId = studentId;
            Name = name;
            AssignmentScore = assignmentScore;
            ExamScore = examScore;
        }

        public override string ToString()
        {
            return $"ID: {StudentId}, Name: {Name}, Assignment Score: {AssignmentScore}, " +
                    $"Exam Score: {ExamScore}, Total Score: {TotalScore}, Grade: {Grade}";
        }
    }
}