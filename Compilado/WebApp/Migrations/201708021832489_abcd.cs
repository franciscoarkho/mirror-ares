namespace CBB_ARES.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class abcd : DbMigration
    {
        public override void Up()
        {
        }
        
        public override void Down()
        {
            AddColumn("dbo.GuiaDespacho", "cm_adit2", c => c.String());
            AddColumn("dbo.GuiaDespacho", "cm_adit1", c => c.String());
            DropColumn("dbo.GuiaDespacho", "um_adit2");
            DropColumn("dbo.GuiaDespacho", "um_adit1");
        }
    }
}
