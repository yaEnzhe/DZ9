using dz9.Interfaces;
using System;
using System.Linq;

namespace dz9.Classes
{
    internal class ACipher : ICipher
    {
        public string Str;

        public ACipher(string str)
        {
            this.Str = str;
        }

        public void Decode()
        {
            string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
            char[] theString = Str.ToUpper().ToArray();
            char[] letters = alphabet.ToArray();
            if (Str.All(char.IsDigit))
            {
                Console.WriteLine("Ошибка, строка должна состоять из букв русского алфавита");
            }
            else
            {
                for (int i = 0; i < theString.Length; i++)
                {
                    for (int j = 0; j < letters.Length; j++)
                    {
                        if (theString[i] == letters[j] && theString[i] != letters[0])
                        {
                            theString[i] = letters[j - 1];
                            break;
                        }
                        else if (theString[i] == letters[0])
                        {
                            theString[i] = letters[letters.Length-1];
                            break;
                        }
                    }
                }
                Console.WriteLine($"Строка расшифрована: ");
                foreach (char letter in theString)
                {
                    Console.Write(letter);
                }
            }
        }
        public void Encode()
        {
            string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
            char[] theString = Str.ToUpper().ToArray();
            char[] letters = alphabet.ToArray();
            if (Str.All(char.IsDigit))
            {
                Console.WriteLine("Ошибка, строка должна состоять из букв русского алфавита");
            }
            else
            {
                for (int i = 0; i < theString.Length; i++)
                {
                    for (int j = 0; j < letters.Length; j++)
                    {
                        if (theString[i] == letters[j] && theString[i] != letters[letters.Length - 1])
                        {
                            theString[i] = letters[j + 1];
                            break;
                        }
                        else if (theString[i] == letters[letters.Length - 1])
                        {
                            theString[i] = letters[0];
                            break;
                        }
                    }
                }
                Console.WriteLine($"Строка зашифрована: ");
                foreach (char letter in theString)
                {
                    Console.Write(letter);
                }
            }
        }
    }
}
