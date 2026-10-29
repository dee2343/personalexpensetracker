bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("===== My Program =====");
    Console.WriteLine();
    Console.WriteLine("1. Add");
    Console.WriteLine("2. Subtract");
    Console.WriteLine("3. Display Message");
    Console.WriteLine("4. Exit");
    Console.WriteLine();
    Console.Write("Enter your choice: ");

    string? choiceInput = Console.ReadLine();
    Console.WriteLine();

    if (!int.TryParse(choiceInput, out int choice))
    {
        Console.WriteLine("Invalid choice. Please enter a number from 1 to 4.");
        Console.WriteLine();
        continue;
    }

    switch (choice)
    {
        case 1:
        case 2:
            Console.Write("Enter first number: ");
            string? firstNumberInput = Console.ReadLine();
            Console.Write("Enter second number: ");
            string? secondNumberInput = Console.ReadLine();

            if (decimal.TryParse(firstNumberInput, out decimal firstNumber) &&
                decimal.TryParse(secondNumberInput, out decimal secondNumber))
            {
                decimal result = choice == 1
                    ? firstNumber + secondNumber
                    : firstNumber - secondNumber;

                Console.WriteLine();
                Console.WriteLine($"Result: {result}");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Please enter valid numbers.");
            }

            Console.WriteLine();
            break;
        case 3:
            Console.WriteLine("Have a great day!");
            Console.WriteLine();
            break;
        case 4:
            isRunning = false;
            Console.WriteLine("Goodbye!");
            break;
        default:
            Console.WriteLine("Invalid choice. Please enter a number from 1 to 4.");
            Console.WriteLine();
            break;
    }
}