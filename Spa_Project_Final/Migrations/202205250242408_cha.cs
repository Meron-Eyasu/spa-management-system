namespace Spa_Project_Final.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class cha : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.tblSuppliers", "Start_date", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.tblSuppliers", "Start_date", c => c.String());
        }
    }
}
