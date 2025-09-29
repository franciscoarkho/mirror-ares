namespace CBB_ARES.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class asd : DbMigration
    {
        public override void Up()
        {
        }
        
        public override void Down()
        {
            DropColumn("dbo.GuiaDespacho", "cm_adit2");
            DropColumn("dbo.GuiaDespacho", "cm_adit1");
            DropColumn("dbo.GuiaDespacho", "aditivo_2");
            DropColumn("dbo.GuiaDespacho", "aditivo_1");
            DropColumn("dbo.GuiaDespacho", "cantidad_aditivo_2");
            DropColumn("dbo.GuiaDespacho", "cantidad_aditivo_1");
            DropColumn("dbo.GuiaDespacho", "cantidad_real");
            DropColumn("dbo.GuiaDespacho", "cantidad_teorica");
            DropColumn("dbo.GuiaDespacho", "hora_inicio_descarga");
            DropColumn("dbo.GuiaDespacho", "hora_llegada_obra");
            DropColumn("dbo.GuiaDespacho", "hora_carga");
        }
    }
}
