using System.ComponentModel.DataAnnotations;

namespace Cinema.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string? Name { get; set; }

        [StringLength(11,MinimumLength =11,ErrorMessage = "phone must be 11 digits")]
        public string? phone { get; set; }

        public List<Booking>? bookings { get; set; }
    }
}
