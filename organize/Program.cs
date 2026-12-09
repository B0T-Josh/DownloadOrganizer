using System.IO;
using System;
using System.Runtime.ConstrainedExecution;

class DownloadOrganizer
{
    public static string path = ""; 
    static readonly Dictionary<string, string[]> category = new()
    {
        { "Shortcuts", [".lnk"]},
        { "Executables", [".exe", ".msi", ".app", ".dmg", ".bin", ".so", ".dll" ]},
        {"Scripts",  [".sh", ".ps1", ".bat", ".py", ".js", ".ts", ".c", ".cs", ".html", ".css"]},
        {"Images",                 [".png", ".jpg", ".jpeg", ".webp", ".gif", ".svg", ".bmp", ".ico"]},
        {"Video",                  [".mp4", ".mkv", ".mov", ".avi", ".webm", ".mov"]},
        {"Audio",                  [".mp3", ".wav", ".flac", ".aac", ".ogg", ".m4a"]},
        {"Documents",     [".pdf", ".docx", ".xlsx", ".pptx", ".txt", ".md", ".csv", ".rtf"]},
        {"Data",   [".json", ".xml", ".yaml", ".yml", ".toml", ".ini", ".env", ".sql", ".db", ".sqlite"]},
        {"Archives", [".zip", ".tar", ".gz", ".7z", ".rar", ".iso"]},
        {"Fonts",                  [".ttf", ".otf", ".woff", ".woff2"]},
    };
    static void Print(object msg)
    {
        Console.WriteLine(msg);
    }

    static void CheckDir()
    {
        IEnumerable<string> dirs = Directory.EnumerateDirectories(path);
        List<string> missing = [];
        string[] needed = [.. category.Keys];
        foreach(string need in needed)
        {
            if(!dirs.Contains(need))
            {
                missing.Add(need);
            }
        }

        foreach(string missing_dir in missing)
        {
            
            Directory.CreateDirectory(Path.Combine(path, missing_dir));
        }
     }

    static string GetKeyOfDict(string target)
    {
        bool found = false;
        string key = "";
        for(int i = 0; i < category.Count; i++)
        {
            KeyValuePair<string, string[]>  dict = category.ElementAt(i);
            string ext = Path.GetExtension(Path.Combine(path, target)).ToLower();
            if(dict.Value.Contains(ext))
            {
                found = true;
                key = dict.Key;
                break;
            }
        }

        return found ? key : "";
    }
    
    static bool Move(string file, string dir) 
    {
        try
        {
            File.Move(file, dir, overwrite:true);
        }
        catch(Exception e)
        {
            Print(e);
            return false;
        }
        return true;
    }

    static void ReadFiles()
    {
        string[] files = [.. Directory.EnumerateFiles(path)];

        foreach(string file in files)
        {
            string file_name = Path.GetFileName(file);
            string key = GetKeyOfDict(file);
            string dir = Path.Combine(path, key, file_name);      
            if(!key.IsWhiteSpace())
            {
                if(!Move(file_name, dir))
                {
                    Print("Sorting Failed");
                    break;
                }
            }   
        }
    }

    static void Guide()
    {
        Print("----- File Organizer -----");
        Print("Syntax:\n\torganize [file_path]");
        Print("Example:\n\torganize C:/Users/Username/Downloads");
    }
    static void Main(string[] args)
    {
        if(args.Length == 0)
        {
            Guide();
            return;
        }  

        path = args[0];
        Directory.SetCurrentDirectory(path);   
        CheckDir();
        ReadFiles();
        Print("Sorting Successful");
    }
}