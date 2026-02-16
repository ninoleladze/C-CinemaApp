using CinemaApp.Services;

namespace CinemaApp.Menus
{
    internal class BookingMenu
    {
        public static void Start(BookingService bookingService)
        {
            while (true)
            {
                Console.WriteLine("=== Booking Menu ===");
                Console.WriteLine("1. Book Tickets");
                Console.WriteLine("2. Cancel Booking");
                Console.WriteLine("3. View My Bookings");
                Console.WriteLine("0. Back");
                var k = Console.ReadLine();

                try
                {
                    switch (k)
                    {
                        case "1": bookingService.BookTickets(); break;
                        case "2": bookingService.CancelBooking(); break;
                        case "3": bookingService.ViewMyBookings(); break;
                        case "0": return;
                        default: Console.WriteLine("Invalid"); break;
                    }
                }
                catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            }
        }
    }
}