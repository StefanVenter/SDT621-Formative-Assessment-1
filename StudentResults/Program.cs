using System;

namespace StudentResults
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine();

            double mark1 = GetMark(1);
            double mark2 = GetMark(2);
            double mark3 = GetMark(3);

            double total = mark1 + mark2 + mark3;
            double average = total / 3;
            string result = average >= 50 ? "PASS" : "FAIL";
            string issuedAt = DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");

            Console.WriteLine();
            Console.WriteLine("===== STUDENT RESULTS =====");
            Console.WriteLine("Student Name: " + studentName);
            Console.WriteLine("Total Marks: " + total);
            Console.WriteLine("Average Marks: " + average.ToString("F1"));
            Console.WriteLine("Result: " + result);
            Console.WriteLine("Result Issued At: " + issuedAt);
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static double GetMark(int subjectNumber)
        {
            while (true)
            {
                Console.Write("Enter mark for Subject " + subjectNumber + ": ");
                string input = Console.ReadLine();
                double mark;
                if (double.TryParse(input, out mark))
                {
                    return mark;
                }
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }
    }
}