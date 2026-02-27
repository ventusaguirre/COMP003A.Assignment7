using System.ComponentModel.Design;

namespace COMP003A.Assignment7
{
    internal class Program
    {
        //allows user to choose between displaying: an array of expenses, sum of the expenses, and average of the expenses
        static void Main(string[] args) 
        {
            //declares an array called "expenses" and adds five double values to this collection
            double[] expenses = { 7.98, 9.99, 13.79, 140.45, 260.81 };

            Console.Write("***Daily Expense Tracker***\n\n1. Display Expenses\n2. Show Total\n3. Show Average\n4. Exit\nEnter choice: ");

            //prompts user to choose an item from the above menu; keeps prompting user input until user decides to exit the program
            while (true) 
            {
                //keeps program from crashing in case user inputs a value that cannot be parsed into an integer (such as "abc")
                try
                {
                    int choice = int.Parse(Console.ReadLine());

                    if (choice >= 1 && choice <= 4)
                    {
                        switch (choice)
                        {
                            case 1:
                                Console.WriteLine("\nExpenses: ");

                                for (int i = 0; i < expenses.Length; i++)
                                {
                                    Console.WriteLine($"${expenses[i]}");
                                }

                                Console.Write("\nEnter choice: ");
                                break;

                            case 2:
                                Console.Write($"Sum: ${expenses.Sum()}\n\nEnter choice: ");
                                break;

                            case 3:

                                Console.Write($"Average: ${expenses.Sum() / 2}\n\nEnter choice: ");
                                break;

                            case 4:
                                Console.WriteLine("\nGoodbye!");
                                Environment.Exit(0);
                                break;
                        }

                    }
                    else
                    {
                        Console.Write("Invalid integer. Enter choice: ");
                    }
                }
                catch (FormatException)
                {
                    Console.Write("\nInvalid input. Enter choice: ");
                }

                /* One error I kept running into was if I inputted an integer that was not 1-4.
                   I expected the "catch" function to catch my error and display the error message.
                   However, this was simply bad logic as the code was still able to parse my input
                   from a string value to an integer. The "try" part worked, there was just nothing
                   for the code to do with values outside of 1-4. I added the "else" statement abpve
                   to process such cases of invalid integers */
            }
        }
    }
}
