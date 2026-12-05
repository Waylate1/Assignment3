using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Assignment3
{
    public class Regex
    {
        public void CheckFor2Vowels()
        {
            string? Input = Console.ReadLine().ToLower();
            bool TwoVowels = false;
            string VowelsList = "aeiouy";
            int counter = 0;


            if (string.IsNullOrWhiteSpace(Input))
            {
                Console.WriteLine("Please enter something");
                Input = Console.ReadLine().ToLower();
            }

            foreach (char v in Input)
            {
                if (VowelsList.Contains(v))
                {
                    counter++;

                    if (counter == 2)
                    {
                        TwoVowels = true;
                        break;
                    }
                }
                else if (counter == 1 || counter == 0)
                {
                    TwoVowels = false;
                }
        
            }

            if (TwoVowels == true)
            {
                Console.WriteLine("This has 2 vowels in a row");
            }
            if (TwoVowels == false)
            {
                Console.WriteLine("This does not have 2 vowels in a row");
            }
        }
    }
}
