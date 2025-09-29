using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Data.Entity.Migrations;

namespace CBB_ARES.Models
{
    internal sealed class Configuration : DbMigrationsConfiguration<_Contexto>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }
    }
    public class _Contexto : DbContext
    {

        public _Contexto() : base("ConnectionARESv2")
        {

        }
        public void Semilla()
        {

        }

        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<GuiaDespacho> GuiaDespacho { get; set; }
        public DbSet<Laboratorio> Laboratorio { get; set; }
        public DbSet<Muestra> Muestra { get; set; }
        public DbSet<Obra> Obra { get; set; }
        public DbSet<Probeta> Probeta { get; set; }
        public DbSet<ContactoObra> Contacto { get; set; }
        public DbSet<EstadoMuestra> EstadoMuestra { get; set; }
        public System.Data.Entity.DbSet<CBB_ARES.Models.Certificado> Certificadoes { get; set; }
        public DbSet<Hormigon> Hormigon { get; set; }
        public DbSet<TipoHormigon> TipoHormigon { get; set; }
        public DbSet<Cemento> Cemento { get; set; }
        public DbSet<Centro> Centro { get; set; }
        public DbSet<Colocacion> Colocacion { get; set; }
        public DbSet<Edad> Edad { get; set; }
        public DbSet<Grado> Grado { get; set; }
        public DbSet<NivelConfianza> NivelConfianza { get; set; }
        public DbSet<TamanoMax> TamanoMax { get; set; }
        public DbSet<Cono> Cono { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().HasOptional<Laboratorio>(u => u.laboratorio)
                .WithMany(l => l.usuarios);
        }
    }
}