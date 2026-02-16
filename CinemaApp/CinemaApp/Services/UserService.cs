using System.Text.Json;
using CinemaApp.Models;

namespace CinemaApp.Services
{
    internal class UserService
    {
        private List<User> users = new();
        private string path = "Users.json";
        public static User? CurrentUser = null;

        public void LoadUsers()
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var wrapper = JsonSerializer.Deserialize<UserWrapper>(json);
                if (wrapper?.Users != null) users = wrapper.Users;
            }
        }

        private void SaveData()
        {
            var wrapper = new UserWrapper { Users = users };
            string json = JsonSerializer.Serialize(wrapper, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public void Register()
        {
            Console.Write("Username: "); string username = Console.ReadLine() ?? "";
            Console.Write("Password: "); string password = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new Exception("Username and password required.");
            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("User already exists.");

            users.Add(new User { Username = username, Password = password, Role = "User", Balance = 0.0 });
            SaveData();
            Console.WriteLine("User registered.");
        }

        public void Login()
        {
            Console.Write("Username: "); string username = Console.ReadLine() ?? "";
            Console.Write("Password: "); string password = Console.ReadLine() ?? "";
            var user = users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user == null) throw new Exception("Invalid credentials.");
            CurrentUser = user;
            Console.WriteLine($"Welcome {user.Username}");
        }

        public void DepositBalance()
        {
            if (CurrentUser == null) throw new Exception("Login first.");
            Console.Write("Amount: "); double.TryParse(Console.ReadLine(), out var amt);
            if (amt <= 0) throw new Exception("Amount must be positive.");
            CurrentUser.Balance += amt;
            SaveData();
            Console.WriteLine($"Balance updated: {CurrentUser.Balance:F2}");
        }

        public List<User> GetAllUsers() => users;

        private class UserWrapper { public List<User>? Users { get; set; } }
    }
}