namespace PesajeInteligenteApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateEmpresa : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Empresas", "Telefono", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Empresas", "Telefono", c => c.Int(nullable: false));
        }
    }
}
