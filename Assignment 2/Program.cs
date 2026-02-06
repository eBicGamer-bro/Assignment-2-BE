namespace Assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            do
            {
                Console.WriteLine("Choose a task: ");
                Console.WriteLine("1) Task 1 (Guessing game)\n2) Task 2 (Factorial)\n3) Exit");
                Console.Write("Enter your choice (1-3): ");
                string choice = Console.ReadLine();
                switch(choice)
                {
                    case "1":
                        {
                            int rand = Random.Shared.Next(1, 101);
                            Console.WriteLine("I have chosen a number between 1 and 100.\nYou have 5 attempts to guess it.");
                            for (int i = 0; i < 5; i++)
                            {
                                Console.Write("Attempt " + (i + 1) + "/5 - Enter your guess: ");
                                int guess;
                                if (int.TryParse(Console.ReadLine(), out  guess))
                                {
                                    if (guess == rand)
                                    {
                                        Console.WriteLine("Congratulations! You guessed the correct number!");
                                        break;
                                    }
                                    else if (guess < rand)
                                    {
                                        Console.WriteLine("Too low! Try again\n");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Too high! Try again\n");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Invalid input. Please enter a number.");
                                }
                                if (i == 4)
                                {
                                    Console.WriteLine("The number was " + rand);
                                }

                            }
                        }
                       
                        break;
                    case "2":
                        {
                            Console.Write("Enter a number: ");
                            int number;
                            int fact = 1;
                            if (int.TryParse(Console.ReadLine(), out number))
                            {
                                if (number >= 0)
                                {
                                    for (int i = number; i > 0; i--)
                                        fact *= i;
                                    Console.WriteLine("The factorial of " + number + " is " + fact);
                                }
                                else
                                    Console.WriteLine("Negative numbers have no factorial!");
                            }
                            else
                                Console.WriteLine("Invalid Number!");
                        }
                        break;
                    case "3":
                        Console.WriteLine("Exiting the program.");
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }


            } while (true);
        }
    }
}
