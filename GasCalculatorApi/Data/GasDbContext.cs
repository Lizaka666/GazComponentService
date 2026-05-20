using GasCalculatorApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GasCalculatorApi.Data
{
    public class GasDbContext : DbContext
    {
        public GasDbContext(DbContextOptions<GasDbContext> options) : base(options) { }

        public DbSet<Gas> Gases { get; set; }
        public DbSet<Mixture> Mixtures { get; set; }
        public DbSet<MixtureItem> MixtureItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Заполняем справочник ГАЗОВ (чистые константы)
            modelBuilder.Entity<Gas>().HasData(
                new Gas { Id = 1, Name = "N2", M = 28.01348, Z = 0.99976 },
                new Gas { Id = 2, Name = "CH4", M = 16.04276, Z = 0.99814 },
                new Gas { Id = 3, Name = "C3H8", M = 44.09652, Z = 0.98306 },
                new Gas { Id = 4, Name = "C2H4", M = 28.05376, Z = 0.99394 },
                new Gas { Id = 5, Name = "C2H2", M = 26.0372, Z = 0.9927 },
                new Gas { Id = 6, Name = "C2H6", M = 30.06964, Z = 0.99197 }
            );

            // 2. Создаем саму СМЕСЬ (выносим Давление и Объем сюда)
            modelBuilder.Entity<Mixture>().HasData(
                new Mixture
                {
                    Id = 1,
                    Name = "ПГС-1 (из задания)",
                    Pressure = 110, // Значение из строки "Давление"
                    Volume = 10     // Значение из строки "Объём"
                }
            );

            // 3. Связываем смесь с газами и проставляем Номиналы
            modelBuilder.Entity<MixtureItem>().HasData(
                // Азот - это баланс (Nominal = NULL)
                new MixtureItem { Id = 1, MixtureId = 1, GasId = 1, Nominal = null, IsBalanceGas = true },

                // Остальные - примеси с номиналами из таблицы
                new MixtureItem { Id = 2, MixtureId = 1, GasId = 2, Nominal = 0.0005, IsBalanceGas = false },
                new MixtureItem { Id = 3, MixtureId = 1, GasId = 3, Nominal = 0.00001, IsBalanceGas = false },
                new MixtureItem { Id = 4, MixtureId = 1, GasId = 4, Nominal = 0.00004, IsBalanceGas = false },
                new MixtureItem { Id = 5, MixtureId = 1, GasId = 5, Nominal = 0.000007, IsBalanceGas = false },
                new MixtureItem { Id = 6, MixtureId = 1, GasId = 6, Nominal = 0.00015, IsBalanceGas = false }
            );

            // Настройка уникальности связи (один газ в смеси только один раз)
            modelBuilder.Entity<MixtureItem>()
                .HasIndex(mi => new { mi.MixtureId, mi.GasId })
                .IsUnique();
        }
    }
}