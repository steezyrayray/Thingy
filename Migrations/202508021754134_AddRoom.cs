namespace Thingy.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRoom : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Thingies", "UserId", "dbo.Users");
            DropIndex("dbo.Thingies", new[] { "UserId" });
            CreateTable(
                "dbo.Rooms",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        UserId = c.Int(nullable: false),
                        IsFavorite = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            AddColumn("dbo.Thingies", "RoomId", c => c.Int(nullable: false));
            CreateIndex("dbo.Thingies", "RoomId");
            AddForeignKey("dbo.Thingies", "RoomId", "dbo.Rooms", "Id", cascadeDelete: true);
            DropColumn("dbo.Thingies", "UserId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Thingies", "UserId", c => c.Int(nullable: false));
            DropForeignKey("dbo.Thingies", "RoomId", "dbo.Rooms");
            DropForeignKey("dbo.Rooms", "UserId", "dbo.Users");
            DropIndex("dbo.Thingies", new[] { "RoomId" });
            DropIndex("dbo.Rooms", new[] { "UserId" });
            DropColumn("dbo.Thingies", "RoomId");
            DropTable("dbo.Rooms");
            CreateIndex("dbo.Thingies", "UserId");
            AddForeignKey("dbo.Thingies", "UserId", "dbo.Users", "Id", cascadeDelete: true);
        }
    }
}
