namespace CinemaApp.Models
{
    internal class Booking
    {
        private static int _autoId = 1;
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ShowtimeId { get; set; }
        public List<string> Seats { get; set; } = new();
        public double TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Active";

        public Booking()
        {
            if (Id == 0) Id = _autoId++;
        }

        public override string ToString()
        {
            return $"[{Id}] User:{UserId} Showtime:{ShowtimeId} Seats:{string.Join(",", Seats)} Price:{TotalPrice:F2} Status:{Status}";
        }
    }
}