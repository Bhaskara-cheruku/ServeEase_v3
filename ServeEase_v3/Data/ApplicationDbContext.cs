using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ServeEase_v3.Models;


namespace ServeEase_v3.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Provider> Providers { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Availability> Availabilities { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Review> reviews { get; set; }
        public DbSet<Slot> ServiceSlots {  get; set; }

        public DbSet<UserAddress> UserAddresses {  get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Chat>Chats { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Service)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            // User to Bookings (One-to-Many)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.user)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
            .HasOne(b => b.BookingAddress)
            .WithMany()
            .HasForeignKey("BookingAddressId")
            .OnDelete(DeleteBehavior.NoAction);

        }

    }
}
