using System.Globalization;

namespace Mission03Assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // List that stores all food items currently in inventory
            List<FoodItem> foodItems = new List<FoodItem>();

            // Main menu loop control
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("Food Bank Inventory System");
                Console.WriteLine("1. Add Food Item");
                Console.WriteLine("2. Delete Food Item");
                Console.WriteLine("3. Print Food Item List");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option (1-4): ");

                // ReadLine can return null, so default to "" to avoid null values
                string choice = Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    AddFoodItem(foodItems);
                }
                else if (choice == "2")
                {
                    DeleteFoodItem(foodItems);
                }
                else if (choice == "3")
                {
                    PrintFoodItems(foodItems);
                }
                else if (choice == "4")
                {
                    // End the program loop
                    running = false;
                }
                else
                {
                    // Basic error handling for invalid menu selections
                    Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");
                }
            }

            Console.WriteLine("Goodbye!");
        }

        // Prompts the user for item info, creates a FoodItem, and adds it to the list
        static void AddFoodItem(List<FoodItem> foodItems)
        {
            Console.Write("Enter food name: ");
            string name = ReadNonEmptyString();

            Console.Write("Enter food category: ");
            string category = ReadNonEmptyString();

            Console.Write("Enter quantity (0 or more): ");
            int quantity = ReadIntMin(0);

            // Date must match the requested format
            Console.Write("Enter expiration date (yyyy-mm-dd): ");
            DateTime expirationDate = ReadDate("yyyy-MM-dd");

            FoodItem item = new FoodItem(name, category, quantity, expirationDate);
            foodItems.Add(item);

            Console.WriteLine("Food item added.");
        }

        // Deletes a single FoodItem chosen by the user (by list number)
        static void DeleteFoodItem(List<FoodItem> foodItems)
        {
            if (foodItems.Count == 0)
            {
                Console.WriteLine("No food items to delete.");
                return;
            }

            // Show the list so the user can choose what to remove
            PrintFoodItems(foodItems);

            Console.Write("Enter the item number to delete: ");

            // User enters a 1-based number (1 = first item)
            int selection = ReadIntMin(1);

            if (selection > foodItems.Count)
            {
                Console.WriteLine("That item number does not exist.");
                return;
            }

            // Convert from 1-based selection to 0-based index
            foodItems.RemoveAt(selection - 1);
            Console.WriteLine("Food item deleted.");
        }

        // Prints all current FoodItems in the list
        static void PrintFoodItems(List<FoodItem> foodItems)
        {
            if (foodItems.Count == 0)
            {
                Console.WriteLine("No food items in inventory.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Current Food Items:");

            // Loop through all items and print a simple summary line
            for (int i = 0; i < foodItems.Count; i++)
            {
                FoodItem item = foodItems[i];
                Console.WriteLine(
                    $"{i + 1}. Name: {item.Name}, Category: {item.Category}, Quantity: {item.Quantity}, Exp: {item.ExpirationDate:yyyy-MM-dd}"
                );
            }
        }
        
        // Reads a non-empty string (keeps prompting until the user types something)
        static string ReadNonEmptyString()
        {
            while (true)
            {
                string input = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.Write("Please enter a value: ");
            }
        }

        // Reads an integer that must be >= min (prevents negative quantities, etc.)
        static int ReadIntMin(int min)
        {
            while (true)
            {
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int value) && value >= min)
                {
                    return value;
                }

                Console.Write($"Please enter a whole number {min} or greater: ");
            }
        }

        // Reads a date in a specific format (keeps prompting until it's valid)
        static DateTime ReadDate(string format)
        {
            while (true)
            {
                string input = Console.ReadLine() ?? "";

                if (DateTime.TryParseExact(
                        input,
                        format,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime date))
                {
                    return date;
                }

                Console.Write($"Please enter a date in the format {format}: ");
            }
        }
    }
}