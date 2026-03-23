using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Zone> Zones { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingRoom> BookingRooms { get; set; }
        public DbSet<EventService> EventServices { get; set; }
        public DbSet<Tour> Tours { get; set; }
        public DbSet<News> News { get; set; }
        public DbSet<Faq> Faqs { get; set; }
        public DbSet<Amenity> Amenities { get; set; }
        public DbSet<ContactRequest> ContactRequests { get; set; }
        public DbSet<EventBooking> EventBookings { get; set; }
        public DbSet<TourBooking> TourBookings { get; set; }
        public DbSet<SystemConfig> SystemConfigs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình các mối quan hệ (giống như bạn đã viết nhưng đổi sang namespace mới)
            modelBuilder.Entity<Room>()
                .HasOne(r => r.Zone)
                .WithMany(z => z.Rooms)
                .HasForeignKey(r => r.ZoneId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookingRoom>()
                .HasOne(br => br.Booking)
                .WithMany(b => b.BookingRooms)
                .HasForeignKey(br => br.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookingRoom>()
                .HasOne(br => br.Room)
                .WithMany(r => r.BookingRooms)
                .HasForeignKey(br => br.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ContactRequest>()
                .HasOne(cr => cr.Customer)
                .WithMany(c => c.ContactRequests)
                .HasForeignKey(cr => cr.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraints & Indexes
            modelBuilder.Entity<Booking>().HasIndex(b => b.BookingCode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.Email);
            modelBuilder.Entity<SystemConfig>().HasIndex(sc => sc.ConfigKey).IsUnique();
        }
    }
}
