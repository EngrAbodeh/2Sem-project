using System;
using System.Collections.Generic;

namespace DAM_1.Models
{
    public class Asset
    {
        public Guid UUID { get; set; }
        public string Name { get; set; }
        public List<string> Tags { get; set; }

        public Asset(string name, List<string> tags)
        {
            UUID = Guid.NewGuid();
            Name = name ?? "Unnamed";
            Tags = tags ?? new List<string>();
        }

        public void Display()
        {
            Console.WriteLine($"UUID: {UUID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Tags: {string.Join(", ", Tags)}");
            Console.WriteLine("-----------------------------------");
        }
    }
}
