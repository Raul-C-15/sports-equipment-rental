using System;
using Microsoft.EntityFrameworkCore;
using ProiectInchirieriSportive.Models;

namespace ProiectInchirieriSportive.Data
{
    public class AppDbContext : DbContext
    {
        // Fiecare DbSet reprezintă un tabel din baza de date.
        // Entity Framework Core folosește aceste proprietăți pentru operații CRUD.
        public DbSet<Utilizator> Utilizatori { get; set; }

        public DbSet<Client> Clienti { get; set; }

        public DbSet<Echipament> Echipamente { get; set; }

        public DbSet<Inchiriere> Inchirieri { get; set; }

        public DbSet<Plata> Plati { get; set; }

        public DbSet<Notificare> Notificari { get; set; }

        public DbSet<Raport> Rapoarte { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Se configurează baza de date locală SQLite.
            // Fișierul inchirieri_sportive.db va fi creat automat în folderul aplicației,
            // dacă nu există deja.
            optionsBuilder.UseSqlite("Data Source=inchirieri_sportive.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Date inițiale pentru tabela Utilizatori.
            // Aceste conturi permit autentificarea rapidă ca administrator sau angajat.
            modelBuilder.Entity<Utilizator>().HasData(
                new Utilizator
                {
                    Id = 1,
                    Username = "admin",
                    Parola = "admin",
                    Rol = "Administrator"
                },
                new Utilizator
                {
                    Id = 2,
                    Username = "angajat",
                    Parola = "1234",
                    Rol = "Angajat"
                }
            );

            // Date inițiale pentru tabela Echipamente.
            // Acestea apar automat în aplicație la prima creare a bazei de date.
            modelBuilder.Entity<Echipament>().HasData(
                new Echipament
                {
                    Id = 1,
                    Denumire = "Bicicleta MTB",
                    Categorie = "Biciclete",
                    PretPeZi = 50,
                    StocTotal = 10,
                    StocDisponibil = 10,
                    Stare = "Buna"
                },
                new Echipament
                {
                    Id = 2,
                    Denumire = "Schiuri Atomic",
                    Categorie = "Schi",
                    PretPeZi = 70,
                    StocTotal = 5,
                    StocDisponibil = 5,
                    Stare = "Foarte buna"
                },
                new Echipament
                {
                    Id = 3,
                    Denumire = "Cort 4 persoane",
                    Categorie = "Camping",
                    PretPeZi = 40,
                    StocTotal = 8,
                    StocDisponibil = 8,
                    Stare = "Buna"
                }
            );

            // Notificare inițială, folosită pentru a avea deja un mesaj în sistem.
            modelBuilder.Entity<Notificare>().HasData(
                new Notificare
                {
                    Id = 1,
                    Titlu = "Bun venit",
                    Mesaj = "Aplicația de închirieri echipamente sportive este pregătită.",
                    DataNotificare = new DateTime(2026, 1, 1),
                    Citita = false
                }
            );

            // Raport inițial, folosit ca exemplu la pornirea aplicației.
            modelBuilder.Entity<Raport>().HasData(
                new Raport
                {
                    Id = 1,
                    Titlu = "Raport inițial",
                    Descriere = "Raport generat pentru inițializarea aplicației.",
                    DataGenerare = new DateTime(2026, 1, 1)
                }
            );
        }
    }
}