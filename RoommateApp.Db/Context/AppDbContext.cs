using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RoommateApp.Db.Entities;

namespace RoommateApp.Db.Context
{
    public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Chore> Chores { get; set; }
        public DbSet<Apartment> Apartments { get; set; }
        public DbSet<UserApartment> UserApartments { get; set; } = null!;
        public DbSet<ApartmentCategory> ApartmentCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserApartment>()
                .HasKey(ua => new { ua.UserId, ua.ApartmentId });

            modelBuilder.Entity<UserApartment>()
                .HasOne(ua => ua.User)
                .WithMany(u => u.UserApartments)
                .HasForeignKey(ua => ua.UserId);

            modelBuilder.Entity<UserApartment>()
                .HasOne(ua => ua.Apartment)
                .WithMany(a => a.UserApartments)
                .HasForeignKey(ua => ua.ApartmentId);

            modelBuilder.Entity<Apartment>().HasData(
                new Apartment
                {
                    Id = 1,
                    Name = "Test Apartment",
                    RewardThreshold = 5000,
                    RewardDescription = "Friday Pizza Night! 🍕",
                    CustomColumnsJson = "[]",
                    ResetSchedule = "Weekly",
                    InviteCode = "TEST4B01"
                }
            );

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Kovács Péter", UserName = "peter@roommate.hu", NormalizedUserName = "PETER@ROOMMATE.HU", Email = "peter@roommate.hu", NormalizedEmail = "PETER@ROOMMATE.HU", SecurityStamp = "SEED-STAMP-1", ConcurrencyStamp = "SEED-CONCURRENCY-1" },
                new User { Id = 2, Name = "Tóth Anna", UserName = "anna@roommate.hu", NormalizedUserName = "ANNA@ROOMMATE.HU", Email = "anna@roommate.hu", NormalizedEmail = "ANNA@ROOMMATE.HU", SecurityStamp = "SEED-STAMP-2", ConcurrencyStamp = "SEED-CONCURRENCY-2" },
                new User { Id = 3, Name = "Szabó Máté", UserName = "mate@roommate.hu", NormalizedUserName = "MATE@ROOMMATE.HU", Email = "mate@roommate.hu", NormalizedEmail = "MATE@ROOMMATE.HU", SecurityStamp = "SEED-STAMP-3", ConcurrencyStamp = "SEED-CONCURRENCY-3" }
            );

            modelBuilder.Entity<Chore>().HasData(
                new Chore { Id = 1, Title = "Vacuum living room rug & hallway", Category = "CLEANING", Points = 15, Status = "ToDo", DueDateText = "Today", UserId = 1, ApartmentId = 1 },
                new Chore { Id = 2, Title = "Fix leaky master bath faucet", Category = "MAINTENANCE", Points = 25, Status = "ToDo", DueDateText = "Tomorrow", UserId = 2, ApartmentId = 1 },
                new Chore { Id = 3, Title = "Buy groceries (milk, eggs, fruit)", Category = "SHOPPING", Points = 10, Status = "ToDo", DueDateText = "Dec 24", UserId = 3, ApartmentId = 1 },
                new Chore { Id = 4, Title = "Wipe down all kitchen counters", Category = "CLEANING", Points = 5, Status = "ToDo", DueDateText = "Dec 25", UserId = 2, ApartmentId = 1 },
                new Chore { Id = 5, Title = "Dust bookshelves and tv stand", Category = "CLEANING", Points = 5, Status = "ToDo", DueDateText = "Dec 26", UserId = 1, ApartmentId = 1 },
                new Chore { Id = 6, Title = "Deep clean kitchen oven & stove", Category = "CLEANING", Points = 20, Status = "InProgress", DueDateText = "Today", UserId = 1, ApartmentId = 1 },
                new Chore { Id = 7, Title = "Replace hallway ceiling bulb", Category = "MAINTENANCE", Points = 10, Status = "InProgress", DueDateText = "Tomorrow", UserId = 2, ApartmentId = 1 },
                new Chore { Id = 8, Title = "Pick up toilet paper and laundry soap", Category = "SHOPPING", Points = 10, Status = "InProgress", DueDateText = "Dec 24", UserId = 3, ApartmentId = 1 },
                new Chore { Id = 9, Title = "Take out trash & recycling bins", Category = "CLEANING", Points = 10, Status = "Done", DueDateText = "Done · Dec 21", UserId = 3, ApartmentId = 1 },
                new Chore { Id = 10, Title = "Mop the kitchen tile floors", Category = "CLEANING", Points = 15, Status = "Done", DueDateText = "Done · Dec 22", UserId = 2, ApartmentId = 1 },
                new Chore { Id = 11, Title = "Restock dish soap and hand sanitizer", Category = "SHOPPING", Points = 5, Status = "Done", DueDateText = "Done · Dec 22", UserId = 2, ApartmentId = 1 },
                new Chore { Id = 12, Title = "Tighten loose kitchen cabinet hinge", Category = "MAINTENANCE", Points = 15, Status = "Done", DueDateText = "Done · Dec 23", UserId = 1, ApartmentId = 1 }
            );

            modelBuilder.Entity<UserApartment>().HasData(
                new UserApartment { UserId = 1, ApartmentId = 1, IsAdmin = false },
                new UserApartment { UserId = 2, ApartmentId = 1, IsAdmin = false },
                new UserApartment { UserId = 3, ApartmentId = 1, IsAdmin = false }
            );
        }
    }
}