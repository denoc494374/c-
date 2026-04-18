using CSharpCRUD;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("C# CRUD Application with MySQL");

using (var context = new AppDbContext())
{
    context.Database.EnsureCreated(); // Creates database tables if not exists

    while (true)
    {
        Console.WriteLine("\nChoose an operation:");
        Console.WriteLine("1. Create");
        Console.WriteLine("2. Read");
        Console.WriteLine("3. Update");
        Console.WriteLine("4. Delete");
        Console.WriteLine("5. Exit");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                CreateUser(context);
                break;
            case "2":
                ReadUsers(context);
                break;
            case "3":
                UpdateUser(context);
                break;
            case "4":
                DeleteUser(context);
                break;
            case "5":
                return;
            default:
                Console.WriteLine("Invalid choice");
                break;
        }
    }
}

static void CreateUser(AppDbContext context)
{
    Console.Write("Enter name: ");
    var name = Console.ReadLine();
    Console.Write("Enter email: ");
    var email = Console.ReadLine();
    var user = new User { name = name, email = email };
    context.Users.Add(user);
    context.SaveChanges();
    Console.WriteLine("User created");
}

static void ReadUsers(AppDbContext context)
{
    var users = context.Users.ToList();
    foreach (var u in users)
    {
        Console.WriteLine($"user_id: {u.user_id}, name: {u.name}, email: {u.email}");
    }
}

static void UpdateUser(AppDbContext context)
{
    Console.Write("Enter user_id to update: ");
    var id = int.Parse(Console.ReadLine() ?? "0");
    var user = context.Users.Find(id);
    if (user == null)
    {
        Console.WriteLine("User not found");
        return;
    }
    Console.Write("Enter new name: ");
    user.name = Console.ReadLine();
    Console.Write("Enter new email: ");
    user.email = Console.ReadLine();
    context.SaveChanges();
    Console.WriteLine("User updated");
}

static void DeleteUser(AppDbContext context)
{
    Console.Write("Enter user_id to delete: ");
    var id = int.Parse(Console.ReadLine() ?? "0");
    var user = context.Users.Find(id);
    if (user == null)
    {
        Console.WriteLine("User not found");
        return;
    }
    context.Users.Remove(user);
    context.SaveChanges();
    Console.WriteLine("User deleted");
}
