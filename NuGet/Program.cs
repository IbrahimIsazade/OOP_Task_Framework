using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace NuGet
{
    // 1. Base Class
    public class User
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string City { get; set; }

        // A virtual method that can be overridden by derived classes
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"[User] Name: {Name}, Age: {Age}, City: {City}");
        }
    }

    // 2. Specialized Class: Admin (Inherits from User)
    public class Admin : User
    {
        public string AdminLevel { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Admin] Name: {Name}, Age: {Age}, City: {City}, Level: {AdminLevel}");
        }
    }

    // 3. Specialized Class: RegularUser (Inherits from User)
    public class RegularUser : User
    {
        public string SubscriptionPlan { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Regular] Name: {Name}, Age: {Age}, City: {City}, Plan: {SubscriptionPlan}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "special_users.json"; 

            // Check if file exists to prevent crashes
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Error: The file {filePath} was not found.");
                return;
            }

            // Read the JSON data from the file
            string jsonResponse = File.ReadAllText(filePath);

            // Configure JsonSerializerSettings to handle inheritance via the $type property
            var settings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto
            };

            // Deserialize the JSON array into a List of the base type 'User'
            List<User> users = JsonConvert.DeserializeObject<List<User>>(jsonResponse, settings);

            Console.WriteLine("--- Deserialized User Data ---\n");

            // Loop through all entries and output the data to the console
            foreach (User user in users)
            {
                // Because we used inheritance and overridden methods, 
                // this will automatically call the correct DisplayInfo() for Admins or RegularUsers.
                user.DisplayInfo();
            }

            Console.WriteLine("\nTask Complete.");
        }
    }
}