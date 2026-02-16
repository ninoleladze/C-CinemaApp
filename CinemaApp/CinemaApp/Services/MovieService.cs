using System.Text.Json;
using CinemaApp.Models;

namespace CinemaApp.Services
{
    internal class MovieService
    {
        private List<Movie> movies = new();
        private string path = "Movies.json";

        public void LoadMovies()
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var wrapper = JsonSerializer.Deserialize<MovieWrapper>(json);
                if (wrapper?.Movies != null) movies = wrapper.Movies;
            }
        }

        private void SaveData()
        {
            var wrapper = new MovieWrapper { Movies = movies };
            string json = JsonSerializer.Serialize(wrapper, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public void ViewMovies()
        {
            if (!movies.Any()) throw new Exception("No movies available.");
            foreach (var m in movies) Console.WriteLine(m);
        }

        public void AddMovie()
        {
            var m = new Movie();

            Console.Write("Title: ");
            m.Title = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(m.Title))
                throw new Exception("Title cannot be empty.");

            Console.Write("Genre: ");
            m.Genre = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(m.Genre))
                throw new Exception("Genre cannot be empty.");

            Console.Write("Duration (minutes): ");
            if (!int.TryParse(Console.ReadLine(), out var d) || d <= 0)
                throw new Exception("Duration must be a positive number.");
            m.Duration = d;

            Console.Write("Age Restriction: ");
            if (!int.TryParse(Console.ReadLine(), out var a) || a < 0)
                throw new Exception("Age restriction must be a non-negative number.");
            m.AgeRestriction = a;

            Console.Write("Description: ");
            m.Description = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(m.Description))
                throw new Exception("Description cannot be empty.");

            Console.Write("Rating (0–10): ");
            if (!double.TryParse(Console.ReadLine(), out var r) || r < 0 || r > 10)
                throw new Exception("Rating must be between 0 and 10.");
            m.Rating = r;

            movies.Add(m);
            SaveData();
            Console.WriteLine($"Movie '{m.Title}' added successfully.");
        }
        public void SearchMovie()
        {
            Console.Write("Search query: ");
            string query = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(query)) throw new Exception("Query required.");

            var found = movies.Where(m =>
                m.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                m.Genre.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!found.Any()) throw new Exception("No movies found.");
            foreach (var m in found) Console.WriteLine(m);
        }
        public void RemoveMovie()
        {
            Console.Write("Movie Id: "); int.TryParse(Console.ReadLine(), out var id);
            var m = movies.FirstOrDefault(x => x.Id == id);
            if (m == null) throw new Exception("Movie not found.");
            movies.Remove(m);
            SaveData();
            Console.WriteLine("Movie removed.");
        }

        public Movie? GetById(int id) => movies.FirstOrDefault(m => m.Id == id);

        private class MovieWrapper { public List<Movie>? Movies { get; set; } }
    }
}