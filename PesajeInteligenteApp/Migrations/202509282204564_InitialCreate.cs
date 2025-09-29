namespace PesajeInteligenteApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Empresas",
                c => new
                    {
                        EmpresaID = c.Int(nullable: false, identity: true),
                        Nombre = c.Int(nullable: false),
                        Codigo = c.Int(nullable: false),
                        Dirección = c.Int(nullable: false),
                        Telefono = c.Int(nullable: false),
                        Ciudad = c.Int(nullable: false),
                        Departamento = c.Int(nullable: false),
                        Pais = c.Int(nullable: false),
                        FechaCreacion = c.DateTime(nullable: false),
                        FechaModificacion = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.EmpresaID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Empresas");
        }
    }
}
