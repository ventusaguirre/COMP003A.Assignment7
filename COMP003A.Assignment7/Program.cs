namespace COMP003A.Assignment7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] expenses = { 7.99, 9.99, 13.79, 140.81, 260.00 };

            Console.Write("***Daily Expense Tracker***\n\n1. Display Expenses\n2. Show Total\n3. Show Average\n4. Exit\n\nEnter choice: ");

            try
            {
                int choice = int.Parse(Console.ReadLine());

                if (choice >= 1 && choice <= 3)
                {
                    switch (choice)
                    {
                        case 1:
                            for (int i = 0; i < expenses.Length; i++)
                            {
                                Console.WriteLine(expenses[i]);
                            }
                                break;

                        case 2:
                            Console.WriteLine(
                                break;

                        case 3: 
                            Console.WriteLine(
                                break;

                        case 4:
                            Environment.Exit(0);
                            break;
                    }
                        
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input.");
            }
        }
    }
}
