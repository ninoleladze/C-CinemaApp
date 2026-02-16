namespace CinemaApp.Models
{
    internal class Showtime
    {
        private static int _autoId = 1;
        public int Id { get; set; }
        public int MovieId { get; set; }
        public DateTime DateTime { get; set; }
        public string Hall { get; set; } = "";
        public int TotalSeats { get; set; } = 100;
        public int AvailableSeats { get; set; }
        public double Price { get; set; }
        public List<string> ReservedSeats { get; set; } = new();

        public Showtime()
        {
            if (Id == 0) Id = _autoId++;
            AvailableSeats = TotalSeats;
        }

        public override string ToString()
        {
            return $"[{Id}] Movie:{MovieId} {DateTime} {Hall} Price:{Price:F2} Seats:{AvailableSeats}/{TotalSeats}";
        }
    }
}