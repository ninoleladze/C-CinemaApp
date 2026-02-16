using CinemaApp.Services;

namespace CinemaApp.Menus
{
    internal class MovieMenu
    {
        public static void Start(MovieService movieService)
        {
            while (true)
            {
                Console.WriteLine("=== Movie Menu ===");
                Console.WriteLine("1. View Movies");
                Console.WriteLine("2. Search Movie");
                Console.WriteLine("3. Add Movie");
                Console.WriteLine("4. Remove Movie");
                Console.WriteLine("0. Back");
                var k = Console.ReadLine();

                try
                {
                    switch (k)
                    {
                        case "1": movieService.ViewMovies(); break;
                        case "2": movieService.SearchMovie(); break;
                        case "3": movieService.AddMovie(); break;
                        case "4": movieService.RemoveMovie(); break;
                        case "0": return;
                        default: Console.WriteLine("Invalid"); break;
                    }
                }
                catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            }
        }
    }
}