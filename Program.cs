// See https://aka.ms/new-console-template for more informatio
using System;

class Program
{
    static void Main()
    {
        string[] words = { "spring", "summer", "autumn", "winter" };
        Random random = new Random();
        int index = random.Next(words.Length);
        string word = words[index];
        char[] hidden = new char[word.Length];
        for (int i = 0; i < word.Length; i++)

        {
            hidden[i] = '_';
        }

        int guesses = 10;
        while (guesses > 0)
        {
            Console.WriteLine("word :" + string.Join("", hidden));
            Console.WriteLine("guesses left : " + guesses);
            Console.Write("Guess a letter: ");
            string input = Console.ReadLine();
            char letter = input[0];
            bool found = false;
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == letter)
                {
                    hidden[i] = letter;
                    found = true;
                }
            }

            if (found == false)
            {
                guesses = guesses - 1;
            }

            if (new string(hidden) == word)
            {
                Console.WriteLine("You won!");
                return;
            }
        }

        Console.WriteLine("You lost!");
        Console.WriteLine("The word was: " + word);
    }
}