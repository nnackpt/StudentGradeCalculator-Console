using System.Text.Json;
using StudentGradeCalculator.Models;

namespace StudentGradeCalculator.Services
{
    public class FileService
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public FileService(string filePath = "students.json")
        {
            _filePath = filePath;
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        public List<Student> LoadStudents()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return new List<Student>();
                }

                string jsonString = File.ReadAllText(_filePath);

                if (string.IsNullOrWhiteSpace(jsonString))
                {
                    return new List<Student>();
                }

                return JsonSerializer.Deserialize<List<Student>>(jsonString) ?? new List<Student>();
            } 
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading students: {ex.Message}");
                return new List<Student>();    
            }
        }

        public bool SaveStudents(List<Student> students)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(students, _jsonOptions);
                File.WriteAllText(_filePath, jsonString);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving students: {ex.Message}");
                return false;
            }
        }

        public bool CreateBackup()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return false;
                }

                string backupPath = $"students_backup_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                File.Copy(_filePath, backupPath);
                Console.WriteLine($"Backup created at: {backupPath}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating backup: {ex.Message}");
                return false;
            }
        }

        public bool DeleteDataFile()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    File.Delete(_filePath);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting data file: {ex.Message}");
                return false;
            }
        }
    }
}