using CineMagic.Database.Configurations;
using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.Context
{
    public class CineMagicScaffoldContext : DbContext
    {
        private readonly ContextConfiguration _contextConfiguration;

        public DbSet<MovieEntity> Movies { get; set; }
        public DbSet<GenreEntity> Genres { get; set; }
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<RentItemEntity> RentItems { get; set; }
        public DbSet<RentEntity> Rents { get; set; }

        public CineMagicScaffoldContext(ContextConfiguration configuration)
        {
            _contextConfiguration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySQL(
                    _contextConfiguration.RootUserConnectionString
                );
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserEntity>()
                .OwnsOne(u => u.Email, email =>
                {
                    email.Property(e => e.Value).HasColumnName("Email");
                    email.Property(e => e.Value).IsRequired();
                    email.HasIndex(e => e.Value).IsUnique();
                }).OwnsOne(u => u.DateOfBirth, email =>
                {
                    email.Property(e => e.Value).HasColumnName("DateOfBirth");
                    email.Property(e => e.Value).IsRequired();                  
                });

            modelBuilder.Entity<GenreEntity>().HasIndex(e => e.Genre).IsUnique();

            //modelBuilder.Entity<UserEntity>()
            //    .HasIndex(u => u.Email.Value)
            //    .IsUnique();
        }
    }
}
