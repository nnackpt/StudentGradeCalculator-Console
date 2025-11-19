using StudentGradeCalculator.Managers;

namespace StudentGradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var manager = new StudentManager();
            bool running = true;

            while(running)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════════════╗");
                Console.WriteLine("║         Student Grade Calculator         ║");
                Console.WriteLine("╚══════════════════════════════════════════╝");
                Console.WriteLine("\n[1] Add Student");
                Console.WriteLine("[2] Show All Students");
                Console.WriteLine("[3] Search Student");
                Console.WriteLine("[4] Edit Student");
                Console.WriteLine("[5] Delete Student");
                Console.WriteLine("[6] Show Stats");
                Console.WriteLine("[0] Exit");
                Console.Write("\nMenu Option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent(manager);
                        break;
                    case "2":
                        DisplayAllStatus(manager);
                        break;
                    case "3":
                        SearchStudent(manager);
                        break;
                    case "4":
                        UpdateStudent(manager);
                        break;
                    case "5":
                        DeleteStudent(manager);
                        break;
                    case "6":
                        DisplayStatistics(manager);
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("\nThanks for using program!");
                        break;
                    default:
                        Console.WriteLine("\nPlease choose a valid option.");
                        Pause();
                        break;
                }
            }
        }

        static void AddStudent(StudentManager manager)
        {
            Console.Clear();
            Console.WriteLine("===Add new Student===\n");

            Console.WriteLine("Student Id: ");
            string id = Console.ReadLine();

            if (manager.GetStudentById(id) != null)
            {
                Console.WriteLine("\nThis student already exists.");
                Pause();
                return;
            }

            Console.Write("First-Last name: ");
            string name = Console.ReadLine();

            Console.Write("Assignment Score (0-40): ");
            if (!double.TryParse(Console.ReadLine(), out double assignmentScore) || assignmentScore < 0 || assignmentScore > 40)
            {
                Console.WriteLine("\nAssignment Score must be a number between 0 and 40.");
                Pause();
                return;
            }

            Console.Write("Exam Score (0-60): ");
            if (!double.TryParse(Console.ReadLine(), out double examScore) || examScore < 0 || examScore > 60)
            {
                Console.WriteLine("\nExam Score must be a number between 0 and 60.");
                Pause();
                return;
            }

            manager.AddStudent(id, name, assignmentScore, examScore);
            Console.WriteLine("\nAdd student successfully!");
            Pause();
        }

        static void DisplayAllStatus(StudentManager manager)
        {
            Console.Clear();
            Console.WriteLine("===All Students===\n");

            var students = manager.GetAllStudents();
            if (students.Count == 0)
            {
                Console.WriteLine("No students found");
                Pause();
                return;
            }

            Console.WriteLine("┌─────────────┬──────────────────────────┬──────────────────┬────────────┬─────────────┬────────┐");
            Console.WriteLine("│ Student ID  │       First-Last name    │ Assignment Score │ Exam Score │ Total Score │ Grade  │");
            Console.WriteLine("├─────────────┼──────────────────────────┼──────────────────┼────────────┼─────────────┼────────┤");

            foreach (var student in students)
            {
                Console.WriteLine($"| {student.StudentId, -11} | {TruncateString(student.Name, 24), -24} | {student.AssignmentScore,8:F2} | {student.ExamScore,8:F2} | {student.TotalScore,8:F2} | {student.Grade,-5} |");
            }

            Console.WriteLine("└─────────────┴──────────────────────────┴──────────────────┴────────────┴─────────────┴────────┘");
            Pause();
        }

        static void SearchStudent(StudentManager manager)
        {
            Console.Clear();
            Console.WriteLine("===Search Student===\n");
            Console.Write("Keyword: ");
            string keyword = Console.ReadLine();

            var results = manager.SearchStudents(keyword);
            if (results.Count == 0)
            {
                Console.WriteLine("\nNo students found.");
                Pause();
                return;
            }

            Console.WriteLine("┌─────────────┬──────────────────────────┬──────────────────┬────────────┬─────────────┬────────┐");
            Console.WriteLine("│ Student ID  │       First-Last name    │ Assignment Score │ Exam Score │ Total Score │ Grade  │");
            Console.WriteLine("├─────────────┼──────────────────────────┼──────────────────┼────────────┼─────────────┼────────┤");

            foreach (var student in results)
            {
                Console.WriteLine($"| {student.StudentId, -11} | {TruncateString(student.Name, 24), -24} | {student.AssignmentScore,8:F2} | {student.TotalScore,8:F2} | {student.Grade,-5} |");
            };

            Console.WriteLine("└─────────────┴──────────────────────────┴──────────────────┴────────────┴─────────────┴────────┘");
            Pause();
        }

        static void UpdateStudent(StudentManager manager)
        {
            Console.Clear();
            Console.WriteLine("===Edit Student===\n");
            Console.Write("Student Id: ");
            string id = Console.ReadLine();

            var student = manager.GetStudentById(id);
            if (student == null)
            {
                Console.WriteLine("\nNo student found with this id.");
                Pause();
                return;
            }

            Console.WriteLine($"\nStudent Info: {student.Name} - Assignment Score: {student.AssignmentScore}, Exam Score: {student.ExamScore}");
            Console.WriteLine("\nEnter new Info (Press Enter to skip)");

            Console.Write($"New Name [{student.Name}]: ");
            string newName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newName))
                student.Name = newName;

            Console.Write($"New Assignment Score (0-40) [{student.AssignmentScore}]: ");
            string assignInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(assignInput) && double.TryParse(assignInput, out double newAssign) && newAssign >= 0 && newAssign <= 40)
                student.AssignmentScore = newAssign;

            Console.Write($"New Exam Score (0-60) [{student.ExamScore}]: ");
            string examInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(examInput) && double.TryParse(examInput, out double newExam) && newExam >= 0 && newExam <= 60)
                student.AssignmentScore = newExam;

            manager.UpdateStudent(student);
            Console.WriteLine("\nEdit successfully");
            Pause();
        }

        static void DeleteStudent(StudentManager manager)
        {
            Console.Clear();
            Console.WriteLine("===Delete Student===\n");
            Console.Write("Student Id: ");
            string id = Console.ReadLine();

            var student = manager.GetStudentById(id);
            if (student == null)
            {
                Console.WriteLine("\nNo student found with this id.");
                Pause();
                return;
            }

            Console.Write($"\nWant to Delete {student.Name} (Student Id: {student.StudentId}) or not? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                manager.DeleteStudent(id);
                Console.WriteLine("\nDelete successfully");
            } else
            {
                Console.WriteLine("\nCancel Delete");
            }
            Pause();
        }

        static void DisplayStatistics(StudentManager manager)
        {
            Console.Clear();
            Console.WriteLine("===Stats===\n");

            var stats = manager.GetStatistics();
            if (stats["TotalStudents"] == 0)
            {
                Console.WriteLine("No student data");
                Pause();
                return;
            }

            Console.WriteLine($"Total number of students: {stats["TotalStudents"]}");
            Console.WriteLine($"Average Score: {stats["AverageScore"]:F2}");
            Console.WriteLine($"Highest Score: {stats["HighestScore"]:F2}");
            Console.WriteLine($"Lowest Score: {stats["LowestScore"]:F2}");
            Console.WriteLine("\nNumber of student by Grade:");
            Console.WriteLine($"  A  : {stats["GradeA"]}");
            Console.WriteLine($"  B+  : {stats["GradeBPlus"]}");
            Console.WriteLine($"  B  : {stats["GradeB"]}");
            Console.WriteLine($"  C+  : {stats["GradeCPlus"]}");
            Console.WriteLine($"  C  : {stats["GradeC"]}");
            Console.WriteLine($"  D+  : {stats["GradeDPlus"]}");
            Console.WriteLine($"  D  : {stats["GradeD"]}");
            Console.WriteLine($"  F  : {stats["GradeF"]}");
        
            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("\nPress Enter to Continue...");
            Console.ReadLine();
        }

        static string TruncateString(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength - 2) + "..";
        }
    }
}