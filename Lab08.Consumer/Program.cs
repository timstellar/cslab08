using System;
using System.IO;
using System.Xml.Serialization;
using Lab08.Models;

class Program
{
    static void Main(string[] args)
    {
        var filePath = args.Length > 0 ? args[0] : Path.Combine(Directory.GetCurrentDirectory(), "animal.xml");
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File not found: {filePath}");
            return;
        }

        try
        {
            var serializer = new XmlSerializer(typeof(Animal));
            using var fs = File.OpenRead(filePath);
            var animal = (Animal?)serializer.Deserialize(fs);
            if (animal is null)
            {
                Console.WriteLine("Deserialization returned null.");
                return;
            }

            Console.WriteLine("Deserialized object:");
            Console.WriteLine(animal);
            Console.WriteLine($"SayHello: {animal.SayHello()}");
            Console.WriteLine($"Favourite food: {animal.GetFavouriteFood()}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deserializing file: {ex.Message}");
        }
    }
}
