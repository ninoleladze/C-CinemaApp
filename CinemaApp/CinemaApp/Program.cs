using CinemaApp.Menus;
using CinemaApp.Services;

namespace CinemaApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var userService = new UserService();
            var movieService = new MovieService();
            var showtimeService = new ShowtimeService(movieService);
            var bookingService = new BookingService(userService, showtimeService);

            while (true)
            {
                Console.WriteLine("=== CinemaApp ===");
                Console.WriteLine("1. User Menu");
                Console.WriteLine("2. Movie Menu");
                Console.WriteLine("3. Showtime Menu");
                Console.WriteLine("4. Booking Menu");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");
                var key = Console.ReadLine();

                switch (key)
                {
                    case "1": UserMenu.Start(userService); break;
                    case "2": MovieMenu.Start(movieService); break;
                    case "3": ShowtimeMenu.Start(showtimeService); break;
                    case "4": BookingMenu.Start(bookingService); break;
                    case "0": Console.WriteLine("Goodbye!"); return;
                    default: Console.WriteLine("Invalid option."); break;
                }
            }
        }
    }
}