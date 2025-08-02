using FileSystemLib;

namespace FileSystemApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FileSystemUtils.CopyFile("source.txt", "copy.txt");

            FileSystemUtils.SearchWordInFile("source.txt", "test", "report.txt");

            FileSystemUtils.SearchWordInFolder("TestFolder", "apple", "folder_report.txt");
        }
    }
}
