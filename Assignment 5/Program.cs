using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Array of words with varying lengths
            string[] words = { "sky", "forest", "wood", "cloud", "falcon", "owl", "ocean", "water", "bow", "tiny", "arc" };
            // Func delegate that checks if a word has exactly 3 characters
            Func<string, bool> HasThreeCharacters = str => str.Length == 3;
            // Filter the words using the Func delegate
            IEnumerable<string> threeLetterWords = words.Where(HasThreeCharacters);
            // Loop through and print each three-letter word
            foreach (string word in threeLetterWords)
            {
                Console.WriteLine(word);
            }

        }
    }
}
