using Microsoft.EntityFrameworkCore;
using ProyectoVanessa.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoVanessa.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Receta> Recetas { get; set; }
        public DbSet<Ingrediente> Ingredientes { get; set; }

        public AppDbContext()
        {
            // Crea la base de datos si no existe
            SQLitePCL.Batteries_V2.Init();
            this.Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Ruta crítica para iOS y Android
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "recetas.db3");
            optionsBuilder.UseSqlite($"Filename={dbPath}");
        }
    }
}
