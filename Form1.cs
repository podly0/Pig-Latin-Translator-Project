using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Translator_Pig
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BT_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BT_Translate_Click(object sender, EventArgs e)
        {

            string input = TB1.Text;
            string[] words = input.Split(' ');
            List<string> translatedWords = new List<string>();
            foreach (string word in words)
            {
                if (word.Length == 0)
                {
                    translatedWords.Add(word);
                    continue;
                }

                // Separates punctuation from the rest of the word
                int start = 0;
                while (start < word.Length && !char.IsLetterOrDigit(word[start]))
                    start++;

                int end = word.Length - 1;
                while (end >= 0 && !char.IsLetterOrDigit(word[end]))
                    end--;

                if (start > end)
                {
                    translatedWords.Add(word);
                    continue;
                }

                string leading = word.Substring(0, start);
                string core = word.Substring(start, end - start + 1);
                string trailing = word.Substring(end + 1);

                if (core.Length == 0)
                {
                    translatedWords.Add(word);
                    continue;
                }

                string firstLetter = core.Substring(0, 1);
                string restOfWord = core.Substring(1);

                // Makes it to were a Y gets treated as a consonant or a vowel
                string translatedCore;
                if (string.Equals(firstLetter, "y", StringComparison.OrdinalIgnoreCase))
                {
                    translatedCore = restOfWord + firstLetter + "ay";
                }
                else if (vowels.Contains(firstLetter))
                {
                    translatedCore = core + "yay";
                }
                else if (consonants.Contains(firstLetter))
                {
                    translatedCore = restOfWord + firstLetter + "ay";
                }
                else
                {
                    translatedCore = core;
                }

                //readds the punctuation
                translatedWords.Add(leading + translatedCore + trailing);
            }
            TB2.Text = string.Join(" ", translatedWords);

        }

        string[] vowels = { "a", "e", "i", "o", "u", "y", "A", "E", "I", "O", "U", "Y" };

        string[] consonants = { "b", "c", "d", "f", "g", "h", "j", "k", "l", "m", "n", "p", "q", "r", "s", "t", "v", "w", "x", "z", "B", "C", "D", "F", "G", "H", "J", "K", "L", "M", "N", "P", "Q", "R", "S", "T", "V", "W", "X", "Z" };

        private void BT_Clear_Click_1(object sender, EventArgs e)
        {
            TB1.Clear();
            TB2.Clear();
        }
    }
}


