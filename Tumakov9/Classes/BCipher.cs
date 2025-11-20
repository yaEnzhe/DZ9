using dz9.Interfaces;
using System;
using System.Linq;

namespace dz9.Classes
{
    internal class BCipher: ICipher
    {
        public string   Str;

        public BCipher(string str)
        {
            this.Str = str;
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
                        if (theString[i] == letters[j])
                        {
                            theString[i] = letters[letters.Length - (j + 1)];
                            break;
                        }
                    }
                }
                foreach (char letter in theString)
                {
                    Console.Write(letter);
                }
            }
        }
        public void Decode()
        {
            Encode();
        }
    }
}
