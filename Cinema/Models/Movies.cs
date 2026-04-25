using System.ComponentModel.DataAnnotations;

namespace Cinema.Models
{
    public class Movies
    {
        [Key]
        public int MovieId {  get; set; }

        public string ?Title { get; set; }
        public string ?Genre { get; set; }
        public DateTime ?Duration {  get; set; }
        public DateOnly ?ReleaseYear { get; set; }


        public List<Showtimes>? showtiems { get; set; }
    }
}
