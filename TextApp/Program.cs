using TextLib;

namespace TextApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "Madam, in Eden, I'm Adam.";
            Console.WriteLine($"Is palindrome: {TextUtils.IsPalindrome(text)}");

            string paragraph = "Hello! How are you? I'm fine.";
            Console.WriteLine($"Number of sentences: {TextUtils.CountSentences(paragraph)}");

            Console.WriteLine($"Reversed: {TextUtils.ReverseString("hello")}");
        }
    }
}
