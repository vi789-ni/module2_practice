using System;
using System.Collections.Generic;

class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }

    public User(string name, string email, string role)
    {
        Name = name;
        Email = email;
        Role = role;
    }

    public override string ToString()
    {
        return $"User {{ Name = {Name}, Email = {Email}, Role = {Role} }}";
    }
}

class UserManager
{
    private List<User> users = new List<User>();

    public void AddUser(string name, string email, string role)
    {
        users.Add(new User(name, email, role));
    }

    public void RemoveUser(string email)
    {
        users.RemoveAll(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public void UpdateUser(string email, string newName, string newEmail, string newRole)
    {
        foreach (var u in users)
        {
            if (u.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
            {
                u.Name = newName;
                u.Email = newEmail;
                u.Role = newRole;
                break;
            }
        }
    }

    public void PrintUsers()
    {
        if (users.Count == 0)
            Console.WriteLine("Список пользователей пуст.");
        else
            users.ForEach(u => Console.WriteLine(u));
    }
}

class Program
{
    static void Main()
    {
        var manager = new UserManager();
        while (true)
        {
            Console.WriteLine("\nМеню:");
            Console.WriteLine("1. Добавить пользователя");
            Console.WriteLine("2. Удалить пользователя");
            Console.WriteLine("3. Обновить пользователя");
            Console.WriteLine("4. Показать всех пользователей");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите действие: ");
            var choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Имя: ");
                var name = Console.ReadLine();
                Console.Write("Email: ");
                var email = Console.ReadLine();
                Console.Write("Роль: ");
                var role = Console.ReadLine();
                manager.AddUser(name, email, role);
            }
            else if (choice == "2")
            {
                Console.Write("Email пользователя для удаления: ");
                var email = Console.ReadLine();
                manager.RemoveUser(email);
            }
            else if (choice == "3")
            {
                Console.Write("Email пользователя для обновления: ");
                var email = Console.ReadLine();
                Console.Write("Новое имя: ");
                var newName = Console.ReadLine();
                Console.Write("Новый email: ");
                var newEmail = Console.ReadLine();
                Console.Write("Новая роль: ");
                var newRole = Console.ReadLine();
                manager.UpdateUser(email, newName, newEmail, newRole);
            }
            else if (choice == "4")
            {
                manager.PrintUsers();
            }
            else if (choice == "5")
            {
                Console.WriteLine("Выход из программы...");
                break;
            }
            else
            {
                Console.WriteLine("Неверный выбор, попробуйте снова.");
            }
        }
    }
}
