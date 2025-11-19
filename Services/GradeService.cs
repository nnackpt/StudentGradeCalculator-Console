namespace StudentGradeCalculator.Services
{
    public static class GradeService
    {
        public static string CalculateGrade(double totalScore)
        {
            if (totalScore >= 80) return "A";
            if (totalScore >= 75) return "B+";
            if (totalScore >= 70) return "B";
            if (totalScore >= 65) return "C+";
            if (totalScore >= 60) return "C";
            if (totalScore >= 55) return "D+";
            if (totalScore >= 50) return "D";
            return "F";
        }

        public static double GradeToGPA(string grade)
        {
            return grade switch
            {
                "A" => 4.0,
                "B+" => 3.5,
                "B" => 3.0,
                "C+" => 2.5,
                "C" => 2.0,
                "D" => 1.5,
                "D+" => 1.0,
                "F" => 0.0,
                _ => 0.0
            };
        }

        public static bool IsPassed(string grade)
        {
            return grade != "F";
        }
    }
}