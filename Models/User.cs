using System.ComponentModel.DataAnnotations;

namespace Thingy.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; }
        public string HashedPassword { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
