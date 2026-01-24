namespace Mission3;

class Program
{
    static void Main(string[] args)
    {
        List<FoodItem> inventory = new List<FoodItem>();

        while (true)
        {
            // Option Menu
            Console.WriteLine("\n=== Food Bank Inventory System ===");
            Console.WriteLine("1) Add Food Item");
            Console.WriteLine("2) Delete Food Item");
            Console.WriteLine("3) Print Current Food Items");
            Console.WriteLine("4) Exit");
            Console.Write("Choose an option (1-4): ");

            // Method w/ Error Handling
            int choice = ReadIntInRange(1, 4);

            switch (choice)
            {
                case 1:
                    AddFoodItem(inventory);
                    break;
                case 2:
                    DeleteFoodItem(inventory);
                    break;
                case 3:
                    PrintInventory(inventory);
                    break;
                case 4:
                    Console.WriteLine("Goodbye!");
                    return;
            }
        }
    }

    static void AddFoodItem(List<FoodItem> inventory)
    {
        Console.Write("\nEnter item name: ");
        string name = ReadNonEmptyString();

        Console.Write("Enter category: ");
        string category = ReadNonEmptyString();

        Console.Write("Enter quantity (0 or more): ");
        int quantity = ReadIntMin(0);

        Console.Write("Enter expiration date (YYYY-MM-DD): ");
        DateTime expDate = ReadDate("yyyy-MM-dd");

        FoodItem item = new FoodItem(name, category, quantity, expDate);
        inventory.Add(item);

        Console.WriteLine("Item added!");
    }

    static void DeleteFoodItem(List<FoodItem> inventory)
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("\nInventory is empty. Nothing to delete.");
            return;
        }

        Console.WriteLine("\nSelect an item to delete:");
        PrintInventory(inventory, showIndexOnly: true);

        Console.Write("Enter item number to delete: ");
        int index = ReadIntInRange(1, inventory.Count) - 1;

        FoodItem removed = inventory[index];
        inventory.RemoveAt(index);

        Console.WriteLine($"Deleted: {removed.name}");
    }

    static void PrintInventory(List<FoodItem> inventory, bool showIndexOnly = false)
    {
        Console.WriteLine("\n=== Current Food Items ===");

        if (inventory.Count == 0)
        {
            Console.WriteLine("No items in inventory.");
            return;
        }

        for (int i = 0; i < inventory.Count; i++)
        {
            if (showIndexOnly)
            {
                Console.WriteLine($"{i + 1}) {inventory[i]}");
            }
            else
            {
                Console.WriteLine($"{i + 1}) {inventory[i]}");
            }
        }
    }

    // ---------- Input Helpers ----------

    static int ReadIntInRange(int min, int max)
    {
        while (true)
        {
            string input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;

            Console.Write($"Please enter a number between {min} and {max}: ");
        }
    }

    static int ReadIntMin(int min)
    {
        while (true)
        {
            string input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min)
                return value;

            Console.Write($"Please enter a whole number {min} or greater: ");
        }
    }

    static string ReadNonEmptyString()
    {
        while (true)
        {
            string input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.Write("Input cannot be empty. Try again: ");
        }
    }

    static DateTime ReadDate(string format)
    {
        while (true)
        {
            string input = Console.ReadLine();

            if (DateTime.TryParse(input, out DateTime date))
                return date.Date;

            Console.Write($"Invalid date. Please use {format}: ");
        }
    }
}
