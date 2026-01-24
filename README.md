# Mission 3

A local food bank needs a system to help them manage their inventory. 
They receive food donations, track what they have, and distribute food to those in need. 
However, they struggle to keep an accurate count of their inventory and 
often end up with expired items still on the shelves.

Your task is to develop a simple Food Bank Inventory System that allows them to track food
items, monitor expiration dates, and manage donations and distributions.

### Parameters
A food item consists of:
* Name (e.g., "Canned Beans")
* Category (e.g., "Canned Goods", "Dairy", "Produce")
* Quantity (e.g., 15 units)
* Expiration Date

### Methods
Your system should provide a menu to allow the user to:
* Add Food Items
* Delete Food Items
* Print List of Current Food Items
* Exit the Program

### Classes
There should be at least two classes in the program (you can add more if you would like):
* Program.cs: Main class that controls the flow of the program and allows the user to choose
what they would like to do and executes those tasks.
* FoodItem: Stores the information for an individual food item.
Use the constructor of the FoodItem to set the information for that food item when it is added.

HINT: You can use a List of FoodItem type to easily add and remove food items objects as
needed.

Make sure to include basic error handling (i.e. make sure the user selects a valid choice, no
negative quantities, etc.)

# Video Notes

## Word Count
Review OOP with Word Tools program

Review in YouTube with: https://www.youtube.com/watch?v=czeY0visDzQ
```csharp
class Program
{
    static void Main(string[] args)
    {
        // Declaration and Instantiation
        WordTools wt = new WordTools();
        
        string quote = "";
        
        Console.WriteLine("Please enter a quote to analyze: ");
        quote = Console.ReadLine();
        
        Console.WriteLine($"Number of Words: {wt.WordCounter(quote)}");
        Console.WriteLine($"Number of Characters: {wt.CharacterCounter(quote)}");
        Console.WriteLine($"Alphabet: ");
        wt.AlphabetCounter(quote);
    }
}
```

```csharp
internal class WordTools
{
    public int WordCounter(string words)
        // public so I can call from the outside
        // returns int for word count
    {
        string[] individualWords = words.Split(" ");
        // splits a string of words into an array with space as the separator

        return individualWords.Length;
    }

    public int CharacterCounter(string words)
    {
        return words.Length;
    }

    public void AlphabetCounter(string words)
    {
        int[] letters = new int[26]; // For the alphabet, beginning with 'a' and going to 'z'
        
        // Loop through the entire string
        for (int i = 0; i < words.Length; i++)
        {
            char c = words[i];
            c = Char.ToLower(c);
            
            if (c >= 97 && c <= 122) // Check to make sure it is a lower case letter using ASCII values
            {
                letters[(c - 97)]++;
            }
        }
        
        // Print results from the array
        for (int i = 0; i < letters.Length; i++)
        {
            char letter = (char)(i + 97);
            Console.WriteLine($"{letter}: {letters[i]}");
        }
    }
}
```