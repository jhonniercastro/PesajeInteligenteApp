namespace PesajeInteligenteApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Empresas", "Nombre", c => c.String());
            AlterColumn("dbo.Empresas", "Dirección", c => c.String());
            AlterColumn("dbo.Empresas", "Ciudad", c => c.String());
            AlterColumn("dbo.Empresas", "Departamento", c => c.String());
            AlterColumn("dbo.Empresas", "Pais", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Empresas", "Pais", c => c.Int(nullable: false));
            AlterColumn("dbo.Empresas", "Departamento", c => c.Int(nullable: false));
            AlterColumn("dbo.Empresas", "Ciudad", c => c.Int(nullable: false));
            AlterColumn("dbo.Empresas", "Dirección", c => c.Int(nullable: false));
            AlterColumn("dbo.Empresas", "Nombre", c => c.Int(nullable: false));
        }
    }
}
