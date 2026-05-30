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
            string[] words = { "sky", "forest", "wood", "cloud", "falcon", "owl", "ocean", "water", "bow", "tiny", "arc" };
            Func<string, bool> HasThreeCharacters = str => str.Length == 3;
            IEnumerable<string> threeLetterWords = words.Where(HasThreeCharacters);
            foreach (string word in threeLetterWords)
            {
                Console.WriteLine(word);
            }


        }
    }
}
