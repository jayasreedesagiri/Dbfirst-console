using System;
using System.Linq;
using DbFirst___Console.Models;  // ✅ Use your namespace here

class Program
{
    static void Main(string[] args)
    {
        using (var context = new EfcoreContext())
        {
            // Get all users from the database
            var users = context.Users.ToList();

            // Display them
            Console.WriteLine("ID\tUsername\tPassword");
            Console.WriteLine("----------------------------------");

            foreach (var user in users)
            {
                Console.WriteLine($"{user.Id}\t{user.Username}\t{user.Password}");
            }
        }

        Console.WriteLine("\nDone. Press any key to exit...");
        Console.ReadKey();
    }
}
