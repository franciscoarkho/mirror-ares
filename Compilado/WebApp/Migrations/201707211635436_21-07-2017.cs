namespace CBB_ARES.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _21072017 : DbMigration
    {
        public override void Up()
        {
           
            AddColumn("dbo.Hormigon", "tipo_Hormigon", c => c.String());
            AddColumn("dbo.Hormigon", "resistencia", c => c.String());
            AddColumn("dbo.Hormigon", "nivelConfianza", c => c.String());
            AddColumn("dbo.Hormigon", "tamanno_Maximo", c => c.String());
            AddColumn("dbo.Hormigon", "cono", c => c.String());
            AddColumn("dbo.Hormigon", "edad", c => c.String());
            AddColumn("dbo.Hormigon", "tipoColocacion", c => c.String());
            AlterColumn("dbo.Muestra", "numeroCertificado", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Muestra", "numeroCertificado", c => c.Int());
            DropColumn("dbo.Hormigon", "tipoColocacion");
            DropColumn("dbo.Hormigon", "edad");
            DropColumn("dbo.Hormigon", "cono");
            DropColumn("dbo.Hormigon", "tamanno_Maximo");
            DropColumn("dbo.Hormigon", "nivelConfianza");
            DropColumn("dbo.Hormigon", "resistencia");
            DropColumn("dbo.Hormigon", "tipo_Hormigon");
            
        }
    }
}
