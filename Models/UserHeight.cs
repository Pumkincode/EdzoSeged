using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EdzoSeged.Models
{
    public class UserHeight
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public double HeightCm { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public AppUser User { get; set; }
    }
}
