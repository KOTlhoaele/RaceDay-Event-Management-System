using Microsoft.EntityFrameworkCore;
using RaceDayAPI.Models;

namespace RaceDayAPI.Data
{
    //The DbContext class is to manage the connection to the database and tables
    public class RaceDayDbContext : DbContext
    {
        public RaceDayDbContext(DbContextOptions<RaceDayDbContext> options) : base(options)
        {
        }

        //These are the DbSet properties to represent the tables in the SQL Server
        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<WeatherInfo> WeatherInfos { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Result> Results { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Disable cascade delete on User
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.User)
                .WithMany(u => u.Registrations)
                .HasForeignKey(r => r.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            //Disable cascade delete on Category
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Category)
                .WithMany(c => c.Registrations)
                .HasForeignKey(r => r.CategoryID)
                .OnDelete(DeleteBehavior.Restrict);

            //Disable cascade delete on Event
            modelBuilder.Entity<Category>()
                .HasOne(c => c.Event)
                .WithMany(e => e.Categories)
                .HasForeignKey(c => c.EventID)
                .OnDelete(DeleteBehavior.Restrict);

            //Disable cascade delete on Event
            modelBuilder.Entity<WeatherInfo>()
                .HasOne(w => w.Event)
                .WithMany(e => e.WeatherInfos)
                .HasForeignKey(w => w.EventID)
                .OnDelete(DeleteBehavior.Restrict);

            //Disable cascade delete on Event
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Organiser)
                .WithMany(u => u.Events)
                .HasForeignKey(e => e.OrganiserID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}