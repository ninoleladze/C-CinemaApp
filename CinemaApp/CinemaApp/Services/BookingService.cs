using System.Text.Json;
using CinemaApp.Models;

namespace CinemaApp.Services
{
    internal class BookingService
    {
        private List<Booking> bookings = new();
        private string path = "Bookings.json";
        private readonly UserService _userService;
        private readonly ShowtimeService _showtimeService;

        public BookingService(UserService us, ShowtimeService ss)
        {
            _userService = us;
            _showtimeService = ss;
        }

        public void LoadBookings()
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var wrapper = JsonSerializer.Deserialize<BookingWrapper>(json);
                if (wrapper?.Bookings != null) bookings = wrapper.Bookings;
            }
        }

        private void SaveData()
        {
            var wrapper = new BookingWrapper { Bookings = bookings };
            string json = JsonSerializer.Serialize(wrapper, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public void BookTickets()
        {
            var user = UserService.CurrentUser ?? throw new Exception("Login first.");
            Console.Write("Showtime Id: "); int.TryParse(Console.ReadLine(), out var sid);
            var showtime = _showtimeService.GetById(sid) ?? throw new Exception("Showtime not found.");

            Console.Write("Seats (comma separated): ");
            var seats = (Console.ReadLine() ?? "")
                .Split(',')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();

            if (!seats.Any()) throw new Exception("No seats selected.");
            if (showtime.AvailableSeats < seats.Count) throw new Exception("Not enough seats.");

            double total = showtime.Price * seats.Count;
            if (user.Balance < total) throw new Exception("Insufficient balance.");

            user.Balance -= total;
            showtime.AvailableSeats -= seats.Count;
            foreach (var seat in seats)
            {
                if (showtime.ReservedSeats.Contains(seat))
                    throw new Exception($"Seat {seat} already reserved.");
                showtime.ReservedSeats.Add(seat);
            }

            var booking = new Booking { UserId = user.Id, ShowtimeId = sid, Seats = seats, TotalPrice = total };
            bookings.Add(booking);
            SaveData();
            Console.WriteLine($"Booked {seats.Count} seats. Total {total:F2}");
        }

        public void CancelBooking()
        {
            var user = UserService.CurrentUser ?? throw new Exception("Login first.");
            Console.Write("Booking Id: "); int.TryParse(Console.ReadLine(), out var bid);
            var booking = bookings.FirstOrDefault(b => b.Id == bid && b.UserId == user.Id && b.Status == "Active");
            if (booking == null) throw new Exception("Booking not found.");

            booking.Status = "Cancelled";
            user.Balance += booking.TotalPrice;

            var showtime = _showtimeService.GetById(booking.ShowtimeId);
            if (showtime != null)
            {
                showtime.AvailableSeats += booking.Seats.Count;
                foreach (var seat in booking.Seats) showtime.ReservedSeats.Remove(seat);
            }

            SaveData();
            Console.WriteLine($"Booking {booking.Id} cancelled. Refunded {booking.TotalPrice:F2}");
        }

        public void ViewMyBookings()
        {
            var user = UserService.CurrentUser ?? throw new Exception("Login first.");
            var list = bookings.Where(b => b.UserId == user.Id).ToList();
            if (!list.Any()) { Console.WriteLine("No bookings."); return; }
            foreach (var b in list) Console.WriteLine(b);
        }

        private class BookingWrapper { public List<Booking>? Bookings { get; set; } }
    }
}