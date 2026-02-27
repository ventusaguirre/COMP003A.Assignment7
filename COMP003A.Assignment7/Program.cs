namespace COMP003A.Assignment7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] expenses = { 7.98, 9.99, 13.79, 140.45, 260.81 };

            Console.Write("***Daily Expense Tracker***\n\n1. Display Expenses\n2. Show Total\n3. Show Average\n4. Exit\nEnter choice: ");

            try
            {
                int choice = int.Parse(Console.ReadLine());

                if (choice >= 1 && choice <= 3)
                {
                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("\nExpenses: ");

                            for (int i = 0; i < expenses.Length; i++)
                            {
                                Console.WriteLine($"${expenses[i]}");
                            }
                            break;

                        case 2:
                            Console.WriteLine($"\nSum: ${expenses.Sum()}");
                            break;

                        case 3:
                            
                            Console.WriteLine($"\nAverage: {expenses.Sum() / 2}");
                            break;
                    }

                }
                else if (choice == 4)
                {
                    Console.WriteLine("\nGoodbye!");
                    Environment.Exit(0);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\nInvalid input.");
            }
        }
    }
}
