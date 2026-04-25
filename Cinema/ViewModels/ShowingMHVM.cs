using Cinema.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema.ViewModels
{
    public class ShowingMHVM
    {
        [Key]
        public int ShowtimeId { get; set; }
        public DateTime StartTime { get; set; }

        public int MovieId { get; set; }
        public int HallId { get; set; }



        [NotMapped]
        public List<Movies> MovieList { get; set; }
        [NotMapped]
        public List<Hall> HallList { get; set; }
        [NotMapped]
        public List<Showtimes> Showtimes { get; set; }

        public DateTime? DateFilter { get; set; }
        public int? MovieFilter { get; set; }
        public int? HallFilter { get; set; }

    }
}