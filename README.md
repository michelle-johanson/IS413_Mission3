# Video Notes

## Word Count
Review OOP with Word Tools program
```csharp
class Program
{
    static void Main(string[] args)
    {
        WordTools wt = new WordTools();
        
        string quote = "";
        
        Console.WriteLine("Please enter a quote to analyze: ");
        quote = Console.ReadLine();
        
        Console.WriteLine($"Quote: {quote}");
        Console.WriteLine($"Number of Words: {wt.WordCounter(quote)}");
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
}
```