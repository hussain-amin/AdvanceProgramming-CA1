using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Simple dictionary to store file extension info
        // Key: extension (e.g., ".mp4")
        // Value: tuple of (FileType, Description, CommonUses)
        var extensions = new Dictionary<string, (string FileType, string Description, string CommonUses)>
        {
            // Video Extensions
            { ".mp4", ("Video", "MPEG-4 Video", "Online streaming, portable devices") },
            { ".avi", ("Video", "Audio Video Interleave", "Legacy video format, older systems") },
            { ".mov", ("Video", "QuickTime Movie", "Mac/Apple systems, professional video") },
            { ".mkv", ("Video", "Matroska Video", "High-quality storage, multiple audio tracks") },
            { ".webm", ("Video", "WebM Video", "Web browsers, online video") },
            { ".flv", ("Video", "Flash Video", "Older streaming, legacy content") },
            { ".wmv", ("Video", "Windows Media Video", "Windows systems, older formats") },
            { ".3gp", ("Video", "3GPP Video", "Mobile phones, compact video") },

            // Audio Extensions
            { ".mp3", ("Audio", "MPEG Audio Layer III", "Music streaming, portable players") },
            { ".wav", ("Audio", "Waveform Audio File Format", "High-quality audio, professional editing") },
            { ".flac", ("Audio", "Free Lossless Audio Codec", "Lossless compression, audiophiles") },
            { ".aac", ("Audio", "Advanced Audio Codec", "Apple devices, high-quality streaming") },
            { ".ogg", ("Audio", "Ogg Vorbis", "Open-source audio, web streaming") },
            { ".m4a", ("Audio", "MPEG-4 Audio", "iTunes, Apple Music") },

            // Document Extensions
            { ".pdf", ("Document", "Portable Document Format", "Universal document sharing, printing") },
            { ".docx", ("Document", "Microsoft Word Document", "Word processing, professional documents") },
            { ".txt", ("Document", "Plain Text File", "Simple text, code comments") },
            { ".xlsx", ("Document", "Microsoft Excel Spreadsheet", "Data analysis, financial records") },
            { ".pptx", ("Document", "Microsoft PowerPoint", "Presentations, slideshows") },
            { ".rtf", ("Document", "Rich Text Format", "Formatted text, cross-platform compatibility") },

            // Image Extensions
            { ".jpg", ("Image", "JPEG Image", "Photos, web images, compression") },
            { ".png", ("Image", "Portable Network Graphics", "Web graphics, transparency support") },
            { ".gif", ("Image", "Graphics Interchange Format", "Animated graphics, simple images") },
            { ".bmp", ("Image", "Bitmap Image", "Simple image format, older systems") },
            { ".svg", ("Image", "Scalable Vector Graphics", "Logos, icons, resolution-independent") },
            { ".tiff", ("Image", "Tagged Image File Format", "Professional photography, archival") },

            // Archive Extensions
            { ".zip", ("Archive", "ZIP Archive", "File compression, multi-file packaging") },
            { ".rar", ("Archive", "RAR Archive", "High compression, split volumes") },
            { ".7z", ("Archive", "7-Zip Archive", "Maximum compression, modern format") },
            { ".tar", ("Archive", "Tape Archive", "Unix/Linux file bundling") },
            { ".gz", ("Archive", "Gzip Compressed", "Linux compression, tar.gz archives") },

            // Code/Programming Extensions
            { ".cs", ("Code", "C# Source Code", "C# programming, .NET development") },
            { ".js", ("Code", "JavaScript Source Code", "Web development, frontend/backend") },
            { ".py", ("Code", "Python Source Code", "Data science, scripting, web apps") },
            { ".java", ("Code", "Java Source Code", "Enterprise apps, cross-platform software") },
            { ".html", ("Code", "HyperText Markup Language", "Web pages, browser display") },
            { ".css", ("Code", "Cascading Style Sheets", "Web styling, page layout") },
            { ".json", ("Code", "JavaScript Object Notation", "Data interchange, configuration files") },
            { ".xml", ("Code", "Extensible Markup Language", "Data storage, web services") }
        };

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== FILE EXTENSION INFORMATION SYSTEM =====");
            Console.WriteLine("1: Search by Extension");
            Console.WriteLine("2: Search by Type");
            Console.WriteLine("3: List All Extensions");
            Console.WriteLine("4: Get Statistics");
            Console.WriteLine("0: Exit");
            Console.Write("Select an option: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SearchByExtension(extensions);
                    break;
                case "2":
                    SearchByType(extensions);
                    break;
                case "3":
                    ListAllExtensions(extensions);
                    break;
                case "4":
                    GetStatistics(extensions);
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Exiting program...");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    static void SearchByExtension(Dictionary<string, (string FileType, string Description, string CommonUses)> extensions)
    {
        Console.Write("\nEnter file extension (e.g., .mp4, .pdf, .jpg): ");
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Error: Extension cannot be empty.");
            return;
        }

        string extension = input.Trim().ToLower();
        if (!extension.StartsWith("."))
        {
            extension = "." + extension;
        }

        if (extensions.ContainsKey(extension))
        {
            var (fileType, description, commonUses) = extensions[extension];
            Console.WriteLine($"\n--- Extension Information ---");
            Console.WriteLine($"Extension: {extension}");
            Console.WriteLine($"File Type: {fileType}");
            Console.WriteLine($"Description: {description}");
            Console.WriteLine($"Common Uses: {commonUses}");
        }
        else
        {
            Console.WriteLine($"Error: Extension '{extension}' not found in database. Please check and try again.");
        }
    }

    static void SearchByType(Dictionary<string, (string FileType, string Description, string CommonUses)> extensions)
    {
        var types = extensions.Values.Select(x => x.FileType).Distinct().OrderBy(x => x).ToList();

        Console.WriteLine("\nAvailable file types:");
        for (int i = 0; i < types.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {types[i]}");
        }

        Console.Write("Select a type number: ");
        if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= types.Count)
        {
            string selectedType = types[choice - 1];
            var matchingExtensions = extensions
                .Where(x => x.Value.FileType == selectedType)
                .OrderBy(x => x.Key)
                .ToList();

            Console.WriteLine($"\n--- {selectedType} Files ---");
            foreach (var ext in matchingExtensions)
            {
                Console.WriteLine($"{ext.Key}:\t{ext.Value.Description}");
            }
        }
        else
        {
            Console.WriteLine("Error: Invalid selection. Please try again.");
        }
    }

    static void ListAllExtensions(Dictionary<string, (string FileType, string Description, string CommonUses)> extensions)
    {
        Console.WriteLine("\n--- All Extensions in Database ---");
        var grouped = extensions.GroupBy(x => x.Value.FileType).OrderBy(g => g.Key);

        int count = 1;
        foreach (var group in grouped)
        {
            Console.WriteLine($"\n{group.Key}:");
            foreach (var ext in group.OrderBy(x => x.Key))
            {
                Console.WriteLine($"  {count}. {ext.Key}: \t{ext.Value.Description}");
                count++;
            }
        }

        Console.WriteLine($"\nTotal extensions: {extensions.Count}");
    }

    static void GetStatistics(Dictionary<string, (string FileType, string Description, string CommonUses)> extensions)
    {
        var stats = extensions.Values.GroupBy(x => x.FileType).ToDictionary(g => g.Key, g => g.Count());

        Console.WriteLine("\n--- Database Statistics ---");

        Console.WriteLine($"{"No. of File Types",-25}{stats.Count}\n");

        foreach (var kvp in stats.OrderBy(x => x.Key))
        {
            Console.WriteLine($"{kvp.Key,-25}{kvp.Value}");
        }
        Console.WriteLine($"\n{"Total Extensions",-25}{extensions.Count}");

    }
}
