using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileSystemLib
{
    public class FileSystemUtils
    {
        public static void CopyFile(string source, string destination)
        {
            File.Copy(source, destination, overwrite: true);
        }

        public static void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string dest = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, dest, overwrite: true);
            }

            foreach (string dir in Directory.GetDirectories(sourceDir))
            {
                string dest = Path.Combine(destDir, Path.GetFileName(dir));
                CopyDirectory(dir, dest);
            }
        }

        public static void DeleteFile(string path)
        {
            if (File.Exists(path)) File.Delete(path);
        }

        public static void DeleteFiles(string[] filePaths)
        {
            foreach (var file in filePaths)
                DeleteFile(file);
        }

        public static void DeleteFilesByMask(string directory, string pattern)
        {
            foreach (var file in Directory.GetFiles(directory, pattern))
                File.Delete(file);
        }

        public static void MoveFile(string source, string destination)
        {
            File.Move(source, destination);
        }

        public static void SearchWordInFile(string filePath, string word, string reportPath)
        {
            var lines = File.ReadAllLines(filePath);
            var matches = lines
                .Select((line, index) => new { line, index })
                .Where(x => x.line.Contains(word))
                .Select(x => $"Line {x.index + 1}: {x.line}");

            File.WriteAllLines(reportPath, matches);
        }

        public static void SearchWordInFolder(string folderPath, string word, string reportPath)
        {
            var files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);
            var results = new StringBuilder();

            foreach (var file in files)
            {
                var lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Contains(word))
                    {
                        results.AppendLine($"{file} - Line {i + 1}: {lines[i]}");
                    }
                }
            }

            File.WriteAllText(reportPath, results.ToString());
        }
    }
}
