using System.ComponentModel.DataAnnotations;

namespace Cinema.Models
{
    public class Hall
    {
        [Key]
        public int HallId { get; set; }
        [Required]
        [StringLength(50)]
        public string? Name { get; set; }
        public int? Capacity { get; set; }

        public List<Showtimes>? showtimes { get; set; }

    }
}
