using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextLib
{
    public class TextUtils
    {
        public static bool IsPalindrome(string text)
        {
            text = text.ToLower();
            string onlyLetters = "";

            foreach (char c in text)
            {
                if (char.IsLetterOrDigit(c))
                {
                    onlyLetters += c;
                }
            }

            int i = 0;
            int j = onlyLetters.Length - 1;

            while (i < j)
            {
                if (onlyLetters[i] != onlyLetters[j])
                    return false;
                i++;
                j--;
            }

            return true;
        }
        public static int CountSentences(string text)
        {
            int count = 0;

            foreach (char c in text)
            {
                if (c == '.' || c == '!' || c == '?')
                {
                    count++;
                }
            }

            return count;
        }

        public static string ReverseString(string text)
        {
            string reversed = "";
            for (int i = text.Length - 1; i >= 0; i--)
            {
                reversed += text[i];
            }

            return reversed;
        }
    }
}
