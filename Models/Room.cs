using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Thingy.Models
{
    public class Room
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        [ForeignKey("User")]
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public bool IsFavorite { get; set; } = false;
    }
}
