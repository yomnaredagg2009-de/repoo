using Cinema.Models;

namespace Cinema.ViewModels
{
    public class BookingUSVM
    {
        public int BookingId { get; set; }
        public DateTime BookingDate { get; set; }
        public int NumberOfSeats { get; set; }

        public int UserId { get; set; }
        public int ShowtimeId { get; set; }

        public List<User> Users { get; set; }
        public List<Showtimes> Showtimes { get; set; }


    
        public List<Booking> bookings { get; set; }
        public int? UserFilter { get; set; }
        public DateTime? DateFilter { get; set; }
    }
}
