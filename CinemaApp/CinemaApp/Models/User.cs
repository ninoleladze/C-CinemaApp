namespace CinemaApp.Models
{
    internal class User
    {
        private static int _autoId = 1;
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "User"; // User / Admin
        public double Balance { get; set; } = 0.0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User()
        {
            if (Id == 0) Id = _autoId++;
        }

        public override string ToString()
        {
            return $"[{Id}] {Username} ({Role}) Balance: {Balance:F2}";
        }
    }
}