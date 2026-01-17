using Microsoft.EntityFrameworkCore;
using ClassLibrary.Entities;

namespace BarkBuddyApi.Data
{
    public class BarkBuddyDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Dog> Dogs { get; set; }
        public BarkBuddyDbContext(DbContextOptions<BarkBuddyDbContext> options) 
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            BuildUser(modelBuilder);
            BuildDog(modelBuilder);
        }

        private void BuildUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.FirstName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(u => u.LastName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(100);
                entity
                    .HasIndex(u => u.Email)
                    .IsUnique();

                entity.Property(u => u.Password)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(u => u.ProfilePictureUrl)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(u => u.BirthDate)
                    .IsRequired();

                entity.Property(u => u.Location)
                    .IsRequired();

                entity.HasOne(u => u.Dog)
                    .WithOne(u => u.User)
                    .HasForeignKey<Dog>(d => d.UserId);
            });
        }

        private void BuildDog(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Dog>(entity => {

                entity.HasKey(d => d.Id);

                entity.Property(d => d.DogProfilePicture)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(d => d.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(d => d.BirthDate)
                    .IsRequired();

                entity.Property(d => d.Breed)
                    .IsRequired();

                entity.Property(d => d.Gender)
                    .IsRequired();

                entity.Property(d => d.Size)
                    .IsRequired();

                entity.Property(d => d.Weight)
                    .IsRequired();

                entity.Property(d => d.Vaccinated)
                    .IsRequired();

                entity.Property(d => d.Siblings)
                    .IsRequired();

                entity.Property(d => d.Energy)
                    .HasDefaultValue(1);

                entity.Property(d => d.FavoriteActivity)
                    .HasMaxLength(100);

                entity.Property(d => d.GoodWithKids)
                    .IsRequired();

                entity.Property(d => d.GoodWithAnimals)
                    .IsRequired();

                entity.Property(d => d.DogBio)
                    .HasMaxLength(1000);

                entity.Property(d => d.Traits)
                    .HasMaxLength(500);

                entity.HasOne(d => d.User)
                    .WithOne(u => u.Dog)
                    .HasForeignKey<Dog>(d => d.UserId);

                entity.HasIndex(d => d.UserId)
                    .IsUnique();

            });
        }
    }
}
