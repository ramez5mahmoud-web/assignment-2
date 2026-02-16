class Program
{
    static void Main()
    {
        string word = "successfully";
        Dictionary<char, int> letterCount = new Dictionary<char, int>();

        foreach (char letter in word)
        {
            if (letterCount.ContainsKey(letter))
            {
                letterCount[letter]++;
            }
            else
            {
                letterCount[letter] = 1;
            }
        }

        Console.WriteLine("Letter counts:");
        foreach (var pair in letterCount)
        {
            Console.WriteLine(pair.Key + " = " + pair.Value);
        }
    }
}