namespace Mission3;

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