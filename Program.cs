using System;

class Program
{
    public static void Main()
    {
        // Number of exam assignments (used to separate exam vs extra credit)
        int examAssignments = 5;

        // Array holding student names
        string[] studentNames = ["Sophia", "Andrew", "Emma", "Logan"];

        // Individual score arrays for each student
        int[] sophiaScores = [90, 86, 87, 98, 100, 94, 90];
        int[] andrewScores = [92, 89, 81, 96, 90, 89];
        int[] emmaScores = [90, 85, 87, 98, 68, 89, 89, 89];
        int[] loganScores = [90, 95, 87, 88, 96, 96];

        // Temporary array to hold scores of the current student
        int[] studentScores = new int[10];

        // Variable to store calculated letter grade
        string currentStudentLetterGrade = "";

        // Clear the console for clean output
        Console.Clear();

        // Print report header
        Console.WriteLine($"Student\t\tExam Score\tOverall Grade\tExtra Credit\n");

        // Loop through each student name
        foreach (string name in studentNames)
        {
            // Store current student name
            string currentStudent = name;

            // Assign correct score array based on student name
            if (currentStudent == "Sophia")
                studentScores = sophiaScores;
            else if (currentStudent == "Andrew")
                studentScores = andrewScores;
            else if (currentStudent == "Emma")
                studentScores = emmaScores;
            else if (currentStudent == "Logan")
                studentScores = loganScores;

            // Counters for assignments
            int gradedAssignments = 0;
            int gradedExtraCreditAssignments = 0;

            // Sum of exam scores and extra credit scores
            int sumExamScores = 0;
            int sumExtraCreditScores = 0;

            // Calculated scores
            decimal currentStudentGrade = 0;            // Overall grade (NOTE: not yet calculated)
            decimal currentStudentExamScore = 0;         // Average exam score
            decimal currentStudentExtraCreditScore = 0;  // Average extra credit score

            // Loop through all scores of the current student
            foreach (int score in studentScores)
            {
                gradedAssignments += 1;

                // First 'examAssignments' scores are exam scores
                if (gradedAssignments <= examAssignments)
                {
                    sumExamScores += score;
                }
                else
                {
                    // Remaining scores are extra credit
                    gradedExtraCreditAssignments += 1;
                    sumExtraCreditScores += score;
                }
            }

            // Calculate average exam score
            currentStudentExamScore = (decimal)(sumExamScores) / examAssignments;

            // Calculate average extra credit score
            currentStudentExtraCreditScore =
                (decimal)(sumExtraCreditScores) / gradedExtraCreditAssignments;

            // Determine letter grade based on overall grade
            // (NOTE: currentStudentGrade is not updated yet – logic remains unchanged)
            if (currentStudentGrade >= 97)
                currentStudentLetterGrade = "A+";
            else if (currentStudentGrade >= 93)
                currentStudentLetterGrade = "A";
            else if (currentStudentGrade >= 90)
                currentStudentLetterGrade = "A-";
            else if (currentStudentGrade >= 87)
                currentStudentLetterGrade = "B+";
            else if (currentStudentGrade >= 83)
                currentStudentLetterGrade = "B";
            else if (currentStudentGrade >= 80)
                currentStudentLetterGrade = "B-";
            else if (currentStudentGrade >= 77)
                currentStudentLetterGrade = "C+";
            else if (currentStudentGrade >= 73)
                currentStudentLetterGrade = "C";
            else if (currentStudentGrade >= 70)
                currentStudentLetterGrade = "C-";
            else if (currentStudentGrade >= 67)
                currentStudentLetterGrade = "D+";
            else if (currentStudentGrade >= 63)
                currentStudentLetterGrade = "D";
            else if (currentStudentGrade >= 60)
                currentStudentLetterGrade = "D-";
            else
                currentStudentLetterGrade = "F";

            // Display student results
            Console.WriteLine(
                $"{currentStudent}\t\t{currentStudentExamScore}\t\t{currentStudentGrade}\t{currentStudentLetterGrade}\t" +
                $"{currentStudentExtraCreditScore} ({(((decimal)sumExtraCreditScores / 10) / examAssignments)} pts)"
            );
        }
        // Pause output so user can read results
        Console.WriteLine("\nPress the Enter key to continue");
        Console.ReadLine();
    }
}
