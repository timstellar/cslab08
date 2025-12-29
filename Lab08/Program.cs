using System;
using System.IO;
using System.Xml.Serialization;
using Lab08.Models;

class Program
{
    static void Main()
    {
        var cow = new Cow
        {
            Name = "Bessie",
            Country = "USA",
            HideFromOtherAnimals = false
        };

        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "animal.xml");

        var serializer = new XmlSerializer(typeof(Animal));
        using (var fs = File.Create(filePath))
        {
            serializer.Serialize(fs, cow);
        }

        Console.WriteLine($"Serialized animal to: {filePath}");
        Console.WriteLine("--- XML Content ---");
        Console.WriteLine(File.ReadAllText(filePath));
    }
}
