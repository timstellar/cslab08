// ...existing code...
using System;
using System.IO;
using System.IO.Compression;
using System.Text;

class Program
{
    static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage: Lab08.FileSearch <startPath> <fileName> [--compress]");
            return 1;
        }

        var startPath = args[0];
        var fileName = args[1];
        var compress = args.Length > 2 && (args[2] == "--compress" || args[2] == "-c");

        if (!Directory.Exists(startPath))
        {
            Console.WriteLine($"Start path does not exist: {startPath}");
            return 2;
        }

        Console.WriteLine($"Searching for '{fileName}' under: {startPath}");

        try
        {
            var files = Directory.EnumerateFiles(startPath, fileName, SearchOption.AllDirectories);
            var found = false;
            foreach (var f in files)
            {
                found = true;
                Console.WriteLine($"Found: {f}");

                Console.WriteLine("--- File contents (using FileStream) ---");
                try
                {
                    using var fs = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.Read);
                    using var sr = new StreamReader(fs, Encoding.UTF8, true);
                    // Reset position to 0 because StreamReader may buffer
                    fs.Seek(0, SeekOrigin.Begin);
                    string? line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        Console.WriteLine(line);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error reading file with FileStream: {ex.Message}");
                }

                if (compress)
                {
                    var gzPath = f + ".gz";
                    try
                    {
                        using var originalFileStream = File.OpenRead(f);
                        using var compressedFileStream = File.Create(gzPath);
                        using var compressor = new GZipStream(compressedFileStream, CompressionLevel.Optimal);
                        originalFileStream.CopyTo(compressor);
                        Console.WriteLine($"Compressed to: {gzPath}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error compressing file: {ex.Message}");
                    }
                }

                Console.WriteLine();
            }

            if (!found)
            {
                Console.WriteLine("No matching files were found.");
                return 3;
            }

            return 0;
        }
        catch (UnauthorizedAccessException ua)
        {
            Console.WriteLine($"Access denied while searching: {ua.Message}");
            return 4;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during search: {ex.Message}");
            return 5;
        }
    }
}
// ...existing code...
