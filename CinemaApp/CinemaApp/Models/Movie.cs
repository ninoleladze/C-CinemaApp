namespace CinemaApp.Models
{
    internal class Movie
    {
        private static int _autoId = 1;
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Genre { get; set; } = "";
        public int Duration { get; set; }
        public int AgeRestriction { get; set; }
        public string Description { get; set; } = "";
        public double Rating { get; set; }

        public Movie()
        {
            if (Id == 0) Id = _autoId++;
        }

        public override string ToString()
        {
            return $"[{Id}] {Title} ({Genre}) {Duration}min Age:{AgeRestriction}+ Rating:{Rating}";
        }
    }
}