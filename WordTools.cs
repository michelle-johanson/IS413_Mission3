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
        int characterCount = 0;
        
        characterCount = words.Length;
        
        return characterCount;
    }

    public string AlphabetCounter(string words)
    {
        
    }
}