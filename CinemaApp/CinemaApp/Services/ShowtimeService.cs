using System.Text.Json;
using CinemaApp.Models;

namespace CinemaApp.Services
{
    internal class ShowtimeService
    {
        private List<Showtime> showtimes = new();
        private string path = "Showtimes.json";
        private readonly MovieService _movieService;

        public ShowtimeService(MovieService ms) { _movieService = ms; }

        public void LoadShowtimes()
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var wrapper = JsonSerializer.Deserialize<ShowtimeWrapper>(json);
                if (wrapper?.Showtimes != null) showtimes = wrapper.Showtimes;
            }
        }

        private void SaveData()
        {
            var wrapper = new ShowtimeWrapper { Showtimes = showtimes };
            string json = JsonSerializer.Serialize(wrapper, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
        public void ViewShowtimes()
        {
            Console.Write("Movie Id: ");
            int.TryParse(Console.ReadLine(), out var mid);
            var list = showtimes.Where(s => s.MovieId == mid).ToList();
            if (!list.Any()) throw new Exception("No showtimes found.");
            foreach (var s in list) Console.WriteLine(s);
        }
        public void AddShowtime()
        {
            var s = new Showtime();

            Console.Write("Movie Id: ");
            if (!int.TryParse(Console.ReadLine(), out var mId) || mId <= 0)
                throw new Exception("Movie Id must be a positive number.");
            s.MovieId = mId;

            if (_movieService.GetById(s.MovieId) == null)
                throw new Exception("Movie not found.");

            Console.Write("Date (yyyy-MM-dd HH:mm): ");
            if (!DateTime.TryParse(Console.ReadLine(), out var dt))
                throw new Exception("Invalid date format. Use yyyy-MM-dd HH:mm.");
            if (dt < DateTime.Now)
                throw new Exception("Showtime must be in the future.");
            s.DateTime = dt;

            Console.Write("Hall: ");
            s.Hall = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(s.Hall))
                throw new Exception("Hall cannot be empty.");

            Console.Write("Price: ");
            if (!double.TryParse(Console.ReadLine(), out var p) || p <= 0)
                throw new Exception("Price must be a positive number.");
            s.Price = p;

            showtimes.Add(s);
            SaveData();
            Console.WriteLine($"Showtime for Movie {s.MovieId} added successfully at {s.DateTime:yyyy-MM-dd HH:mm} in {s.Hall}.");
        }


        public void RemoveShowtime()
        {
            Console.Write("Showtime Id: "); int.TryParse(Console.ReadLine(), out var sid);
            var s = showtimes.FirstOrDefault(x => x.Id == sid);
            if (s == null) throw new Exception("Showtime not found.");
            showtimes.Remove(s);
            SaveData();
            Console.WriteLine("Showtime removed.");
        }

        public Showtime? GetById(int id) => showtimes.FirstOrDefault(s => s.Id == id);

        private class ShowtimeWrapper { public List<Showtime>? Showtimes { get; set; } }
    }
}