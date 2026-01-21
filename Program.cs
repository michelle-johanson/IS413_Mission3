namespace Mission3;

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