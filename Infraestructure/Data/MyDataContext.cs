using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infraestructure.Data
{
    public class MyDataContext:DbContext
    {
        public MyDataContext(DbContextOptions<MyDataContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tarea>()
                .HasOne(t => t.User)
                .WithMany(u => u.Task)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Person - Task (1:N)
            modelBuilder.Entity<Tarea>()
                .HasOne(t => t.Person)
                .WithMany(p => p.Task)
                .HasForeignKey(t => t.PersonId)
                .OnDelete(DeleteBehavior.SetNull);

            // Person - Usuario (1:1)  ← AQUÍ
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Person)
                .WithOne(p => p.User)
                .HasForeignKey<Usuario>(u => u.PersonaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        public DbSet<Person>Persons { get; set; }
        public DbSet<Usuario> Users { get; set; }
        public DbSet<Contacto> Contacts { get; set; }
        public DbSet<Telefono> Phones { get; set; }
        public DbSet<Correo> Emails { get; set; }
        public DbSet<Tarea> Processes { get; set; }

    }
}
