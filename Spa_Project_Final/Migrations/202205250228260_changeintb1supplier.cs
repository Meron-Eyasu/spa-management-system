namespace Spa_Project_Final.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class changeintb1supplier : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.tblSuppliers", "Item", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.tblSuppliers", "Item");
        }
    }
}
