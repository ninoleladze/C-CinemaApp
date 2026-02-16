using CinemaApp.Services;

namespace CinemaApp.Menus
{
    internal class UserMenu
    {
        public static void Start(UserService userService)
        {
            while (true)
            {
                Console.WriteLine("=== User Menu ===");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Deposit Balance");
                Console.WriteLine("0. Back");
                var k = Console.ReadLine();

                switch (k)
                {
                    case "1": userService.Register(); break;
                    case "2": userService.Login(); break;
                    case "3": userService.DepositBalance(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid"); break;
                }
            }
        }
    }
}