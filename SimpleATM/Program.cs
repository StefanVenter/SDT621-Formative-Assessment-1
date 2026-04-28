using System;

namespace SimpleATM
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====");
            Console.WriteLine();

            Console.Write("HI , WHAT IS YOUR NAME? ");
            string name = Console.ReadLine();

            Console.WriteLine($"WELCOME {name.ToUpper()}!");

            double balance = 0;
            while (true)
            {
                Console.Write("Enter account balance: ");
                if (double.TryParse(Console.ReadLine(), out balance))
                    break;
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }

            double withdrawal = 0;
            while (true)
            {
                Console.Write("Enter withdrawal amount: ");
                if (double.TryParse(Console.ReadLine(), out withdrawal))
                {
                    if (withdrawal > balance)
                        Console.WriteLine("Insufficient funds. Please enter a lower amount.");
                    else if (withdrawal <= 0)
                        Console.WriteLine("Withdrawal amount must be greater than zero.");
                    else
                        break;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a numeric value.");
                }
            }

            double updatedBalance = balance - withdrawal;
            string transactionTime = DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");

            Console.WriteLine();
            Console.WriteLine("Withdrawal successful!");
            Console.WriteLine($"Updated Balance: {updatedBalance:F2}");
            Console.WriteLine($"Transaction Time: {transactionTime}");
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}