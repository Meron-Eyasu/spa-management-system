namespace Spa_Project_Final.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class migrationfirst : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CoupleAnnualpacks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackName = c.String(),
                        Service1 = c.String(),
                        Service2 = c.String(),
                        Service3 = c.String(),
                        price = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.CoupleHalfYrpacks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackName = c.String(),
                        Service1 = c.String(),
                        Service2 = c.String(),
                        Service3 = c.String(),
                        price = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.CoupleMonthlypacks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackName = c.String(),
                        Service1 = c.String(),
                        Service2 = c.String(),
                        Service3 = c.String(),
                        price = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.GroupAnnualpacks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackName = c.String(),
                        Service1 = c.String(),
                        Service2 = c.String(),
                        Service3 = c.String(),
                        price = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.GroupHalfYrpacks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackName = c.String(),
                        Service1 = c.String(),
                        Service2 = c.String(),
                        Service3 = c.String(),
                        price = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.GroupMonthlypacks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackName = c.String(),
                        Service1 = c.String(),
                        Service2 = c.String(),
                        Service3 = c.String(),
                        price = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.MembersTables",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        First_Name = c.String(),
                        Middle_Name = c.String(),
                        Last_Name = c.String(),
                        Gender = c.String(),
                        Dob = c.DateTime(nullable: false),
                        PhoneNum = c.String(),
                        Address = c.String(),
                        Email = c.String(),
                        HealthCondition = c.String(),
                        Package_Type = c.String(),
                        Package_Pax = c.String(),
                        Package_Start_date = c.DateTime(nullable: false),
                        picture = c.Binary(),
                        PackId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.NonMemberServices",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Duration = c.Int(nullable: false),
                        price = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TBNonMembers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        First_Name = c.String(),
                        Middle_Name = c.String(),
                        Last_Name = c.String(),
                        Dob = c.DateTime(nullable: false),
                        PhoneNum = c.String(),
                        Address = c.String(),
                        Email = c.String(),
                        HealthCondition = c.String(),
                        Payment = c.Double(nullable: false),
                        ServiceId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.singleAnnualpacks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackName = c.String(),
                        Service1 = c.String(),
                        Service2 = c.String(),
                        Service3 = c.String(),
                        price = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.singleHalfYrpacks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackName = c.String(),
                        Service1 = c.String(),
                        Service2 = c.String(),
                        Service3 = c.String(),
                        price = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.SingleMonthlypacks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackName = c.String(),
                        Service1 = c.String(),
                        Service2 = c.String(),
                        Service3 = c.String(),
                        price = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Foods",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Type = c.String(),
                        Name = c.String(),
                        price = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.tblProducts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Type = c.String(),
                        Name = c.String(),
                        price = c.Double(nullable: false),
                        Entry_date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.tblSuppliers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Phone = c.String(),
                        Email = c.String(),
                        Address = c.String(),
                        Start_date = c.String(),
                        Exeperience = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.tblSuppliers");
            DropTable("dbo.tblProducts");
            DropTable("dbo.Foods");
            DropTable("dbo.SingleMonthlypacks");
            DropTable("dbo.singleHalfYrpacks");
            DropTable("dbo.singleAnnualpacks");
            DropTable("dbo.TBNonMembers");
            DropTable("dbo.NonMemberServices");
            DropTable("dbo.MembersTables");
            DropTable("dbo.GroupMonthlypacks");
            DropTable("dbo.GroupHalfYrpacks");
            DropTable("dbo.GroupAnnualpacks");
            DropTable("dbo.CoupleMonthlypacks");
            DropTable("dbo.CoupleHalfYrpacks");
            DropTable("dbo.CoupleAnnualpacks");
        }
    }
}
