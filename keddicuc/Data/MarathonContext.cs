using MarathonAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace MarathonAPI.Data
{
    public class MarathonContext : DbContext
    {
        public MarathonContext(DbContextOptions<MarathonContext> options)
            : base(options)
        {
        }

        public DbSet<Futo> Futok { get; set; }
        public DbSet<Eredmeny> Eredmenyek { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Kompozit kulcs az Eredmeny táblához
            modelBuilder.Entity<Eredmeny>()
                .HasKey(e => new { e.Futo, e.Kor });

            // Kapcsolat definiálása
            modelBuilder.Entity<Eredmeny>()
                .HasOne(e => e.FutoNavigation)
                .WithMany(f => f.Eredmenyek)
                .HasForeignKey(e => e.Futo)
                .OnDelete(DeleteBehavior.Cascade);

            // Kezdő adatok
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Futo>().HasData(
                new Futo { Fid = 1, Fnev = "Kiss Péter", Szulev = 1985, Szulho = 3, Csapat = "Spartacus", Ffi = 1 },
                new Futo { Fid = 2, Fnev = "Nagy Anna", Szulev = 1990, Szulho = 7, Csapat = "Futók Egyesülete", Ffi = 0 },
                new Futo { Fid = 3, Fnev = "Szabó János", Szulev = 1978, Szulho = 12, Csapat = "Marathon Team", Ffi = 1 },
                new Futo { Fid = 4, Fnev = "Tóth Antal", Szulev = 1988, Szulho = 5, Csapat = "Speedrunners", Ffi = 1 },
                new Futo { Fid = 5, Fnev = "Kovács Eszter", Szulev = 1995, Szulho = 9, Csapat = "Női Futók", Ffi = 0 },
                new Futo { Fid = 6, Fnev = "Horváth Júlia", Szulev = 1992, Szulho = 4, Csapat = "Running Queens", Ffi = 0 }
            );

            modelBuilder.Entity<Eredmeny>().HasData(
                new Eredmeny { Futo = 1, Kor = 1, Ido = 1200, PK = 1, FK = 0 },
                new Eredmeny { Futo = 1, Kor = 2, Ido = 1250, PK = 1, FK = 0 },
                new Eredmeny { Futo = 2, Kor = 1, Ido = 1300, PK = 0, FK = 1 },
                new Eredmeny { Futo = 2, Kor = 2, Ido = 1280, PK = 0, FK = 1 },
                new Eredmeny { Futo = 3, Kor = 1, Ido = 1150, PK = 1, FK = 0 },
                new Eredmeny { Futo = 4, Kor = 1, Ido = 1400, PK = 1, FK = 0 },
                new Eredmeny { Futo = 4, Kor = 2, Ido = 1420, PK = 1, FK = 0 },
                new Eredmeny { Futo = 4, Kor = 3, Ido = 1390, PK = 0, FK = 0 },
                new Eredmeny { Futo = 5, Kor = 1, Ido = 1500, PK = 0, FK = 1 }
            );
        }
    }
}
