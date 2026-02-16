using CinemaApp.Services;

namespace CinemaApp.Menus
{
    internal class ShowtimeMenu
    {
        public static void Start(ShowtimeService showtimeService)
        {
            while (true)
            {
                Console.WriteLine("=== Showtime Menu ===");
                Console.WriteLine("1. View Showtimes");
                Console.WriteLine("2. Add Showtime");
                Console.WriteLine("3. Remove Showtime");
                Console.WriteLine("0. Back");
                var k = Console.ReadLine();

                try
                {
                    switch (k)
                    {
                        case "1": showtimeService.ViewShowtimes(); break;
                        case "2": showtimeService.AddShowtime(); break;
                        case "3": showtimeService.RemoveShowtime(); break;
                        case "0": return;
                        default: Console.WriteLine("Invalid"); break;
                    }
                }
                catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            }
        }
    }
}