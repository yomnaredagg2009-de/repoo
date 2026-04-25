using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }
        public DateTime? BookingDate { get; set; }
        public int NumberOfSeats { get; set; }

        [ForeignKey(nameof(UserId))]
        public int? UserId { get; set; }
        public User? User { get; set; }

        [ForeignKey(nameof(ShowtiemId))]
        public int? ShowtiemId { get; set; }
        public Showtimes? Showtimes { get; set; }

    }
}
