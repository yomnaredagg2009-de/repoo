using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema.Models
{
    public class Showtimes
    {
        [Key]
        public int ShowtimesId { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? StartTime { get; set; }

        [ForeignKey(nameof(MovieId))]
        public int? MovieId { get; set; }
        public Movies? Movies { get; set; }

        [ForeignKey(nameof(HallId))]
        public int? HallId { get; set; }
        public Hall? Hall { get; set; }

        public List<Booking>? bookings { get; set; }
    }
}
