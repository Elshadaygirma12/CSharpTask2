using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        
        string inputString = "Apple, apple! Banana? Apple; banana. apple: APPLE";
        
        Dictionary<string, int> result = GetWordFrequency(inputString);

        
        Console.WriteLine("Word Frequencies:");
        foreach (var entry in result)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value}");
        }
    }

    static Dictionary<string, int> GetWordFrequency(string input)
    {
        
        string lowerInput = input.ToLower();

        
        char[] punctuation = { ' ', '.', ',', ';', ':', '!', '?', '-', '(', ')', '"' };

   
        string[] words = lowerInput.Split(punctuation, StringSplitOptions.RemoveEmptyEntries);


        Dictionary<string, int> frequencies = new Dictionary<string, int>();

        foreach (string word in words)
        {
            if (frequencies.ContainsKey(word))
            {
                frequencies[word]++;
            }
            else
            {
                frequencies[word] = 1;
            }
        }

        return frequencies;
    }
}