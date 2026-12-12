using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace organizer;

public class Organizer
{
    private static readonly Dictionary<string, string[]> Category = new()
    {
        { "Shortcuts", [".lnk"] },
        { "Executables", [".exe", ".msi", ".app", ".dmg", ".bin", ".so", ".dll"] },
        { "Scripts", [".sh", ".ps1", ".bat", ".py", ".js", ".ts", ".c", ".cs", ".html", ".css"] },
        { "Images", [".png", ".jpg", ".jpeg", ".webp", ".gif", ".svg", ".bmp", ".ico"] },
        { "Video", [".mp4", ".mkv", ".mov", ".avi", ".webm"] },
        { "Audio", [".mp3", ".wav", ".flac", ".aac", ".ogg", ".m4a"] },
        { "Documents", [".pdf", ".docx", ".xlsx", ".pptx", ".txt", ".md", ".csv", ".rtf"] },
        { "Data", [".json", ".xml", ".yaml", ".yml", ".toml", ".ini", ".env", ".sql", ".db", ".sqlite"] },
        { "Archives", [".zip", ".tar", ".gz", ".7z", ".rar", ".iso"] },
        { "Fonts", [".ttf", ".otf", ".woff", ".woff2"] },
    };

    public static string Organize(string targetPath)
    {
        if (string.IsNullOrWhiteSpace(targetPath) || !Directory.Exists(targetPath))
        {
            return "Please select a valid folder first.";
        }

        try
        {
            CheckDir(targetPath);
            int movedCount = ReadFiles(targetPath);
            return $"Sorting successful! Organized {movedCount} file(s).";
        }
        catch (Exception ex)
        {
            return $"Sorting failed: {ex.Message}";
        }
    }

    private static void CheckDir(string path)
    {
        foreach (string folderName in Category.Keys)
        {
            string fullSubDir = Path.Combine(path, folderName);
            if (!Directory.Exists(fullSubDir))
            {
                Directory.CreateDirectory(fullSubDir);
            }
        }
    }

    private static string GetCategory(string filePath)
    {
        string ext = Path.GetExtension(filePath).ToLowerInvariant();
        foreach (var pair in Category)
        {
            if (pair.Value.Contains(ext))
            {
                return pair.Key;
            }
        }
        return string.Empty;
    }

    private static int ReadFiles(string path)
    {
        int count = 0;
        foreach (string file in Directory.EnumerateFiles(path))
        {
            string fileName = Path.GetFileName(file);
            string key = GetCategory(file);

            if (!string.IsNullOrWhiteSpace(key))
            {
                string destination = Path.Combine(path, key, fileName);
                File.Move(file, destination, overwrite: true);
                count++;
            }
        }
        return count;
    }
}