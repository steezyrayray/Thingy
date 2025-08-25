using System.Data.Entity;

namespace Thingy.Models
{
    public class ThingyContext : DbContext
    {
        public ThingyContext() : base()
        {

        }

        public DbSet<Thingy> Thingies { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Room> Rooms { get; set; }
    }
}
