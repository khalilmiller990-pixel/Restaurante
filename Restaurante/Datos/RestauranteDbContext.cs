using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Restaurante.Datos
{
    public class RestauranteDbContext : DbContext
    {
        public DbSet<Entidades.Producto> Productos { get; set; }
        public DbSet<Entidades.Categorias> Categorias { get; set; }
        public DbSet<Entidades.Rol> Roles { get; set; }
        public DbSet<Entidades.Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entidades.Usuario>()
                .HasIndex(usuario => usuario.NombreUsuario)
                .IsUnique();

            modelBuilder.Entity<Entidades.Usuario>()
                .HasOne(usuario => usuario.Rol)
                .WithMany(rol => rol.Usuarios)
                .HasForeignKey(usuario => usuario.RolId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;uid=sa;pwd=1750050484;Database=RestauranteDb" +
                ";Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
