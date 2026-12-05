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
                new Apartment { Id = 1, Name = "Test Apartment", RewardThreshold = 5000, ResetSchedule = "Weekly", InviteCode = "TEST4B01" }
            );

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Barzaghi Sebastian David", UserName = "szebi@roommate.hu", NormalizedUserName = "SZEBI@ROOMMATE.HU", Email = "szebi@roommate.hu", NormalizedEmail = "SZEBI@ROOMMATE.HU", SecurityStamp = "SEED-STAMP-1", ConcurrencyStamp = "SEED-CONCURRENCY-1" },
                new User { Id = 2, Name = "Kajtár Máté", UserName = "kajti@roommate.hu", NormalizedUserName = "KAJTI@ROOMMATE.HU", Email = "kajti@roommate.hu", NormalizedEmail = "KAJTI@ROOMMATE.HU", SecurityStamp = "SEED-STAMP-2", ConcurrencyStamp = "SEED-CONCURRENCY-2" },
                new User { Id = 3, Name = "Papp Ádám", UserName = "pappito@roommate.hu", NormalizedUserName = "PAPPITO@ROOMMATE.HU", Email = "pappito@roommate.hu", NormalizedEmail = "PAPPITO@ROOMMATE.HU", SecurityStamp = "SEED-STAMP-3", ConcurrencyStamp = "SEED-CONCURRENCY-3" },
                new User { Id = 5, Name = "Bognár Balázs László", UserName = "ujvi@roommate.hu", NormalizedUserName = "UJVI@ROOMMATE.HU", Email = "ujvi@roommate.hu", NormalizedEmail = "UJVI@ROOMMATE.HU", SecurityStamp = "SEED-STAMP-5", ConcurrencyStamp = "SEED-CONCURRENCY-5" },
                new User { Id = 6, Name = "Fábián Edina", UserName = "dina@roommate.hu", NormalizedUserName = "DINA@ROOMMATE.HU", Email = "dina@roommate.hu", NormalizedEmail = "DINA@ROOMMATE.HU", SecurityStamp = "SEED-STAMP-6", ConcurrencyStamp = "SEED-CONCURRENCY-6" },
                new User { Id = 7, Name = "Léránt Anna", UserName = "ana@roommate.hu", NormalizedUserName = "ANA@ROOMMATE.HU", Email = "ana@roommate.hu", NormalizedEmail = "ANA@ROOMMATE.HU", SecurityStamp = "SEED-STAMP-7", ConcurrencyStamp = "SEED-CONCURRENCY-7" }
            );

            modelBuilder.Entity<Chore>().HasData(
                new Chore { Id = 1, Title = "Vacuum living room rug & hallway", Category = "CLEANING", Points = 15, Status = "ToDo", DueDateText = "Today", UserId = 1, ApartmentId = 1 },
                new Chore { Id = 2, Title = "Fix leaky master bath faucet", Category = "MAINTENANCE", Points = 25, Status = "ToDo", DueDateText = "Tomorrow", UserId = 2, ApartmentId = 1 },
                new Chore { Id = 3, Title = "Buy groceries (milk, eggs, fruit)", Category = "SHOPPING", Points = 10, Status = "ToDo", DueDateText = "Oct 24", UserId = 3, ApartmentId = 1 },
                new Chore { Id = 4, Title = "Wipe down all kitchen counters", Category = "CLEANING", Points = 5, Status = "ToDo", DueDateText = "Oct 25", UserId = 2, ApartmentId = 1 },
                new Chore { Id = 5, Title = "Dust bookshelves and tv stand", Category = "CLEANING", Points = 5, Status = "ToDo", DueDateText = "Oct 26", UserId = 1, ApartmentId = 1 },
                new Chore { Id = 6, Title = "Deep clean kitchen oven & stove", Category = "CLEANING", Points = 20, Status = "InProgress", DueDateText = "Today", UserId = 1, ApartmentId = 1 },
                new Chore { Id = 7, Title = "Replace hallway ceiling bulb", Category = "MAINTENANCE", Points = 10, Status = "InProgress", DueDateText = "Tomorrow", UserId = 2, ApartmentId = 1 },
                new Chore { Id = 8, Title = "Pick up toilet paper and laundry soap", Category = "SHOPPING", Points = 10, Status = "InProgress", DueDateText = "Oct 24", UserId = 3, ApartmentId = 1 },
                new Chore { Id = 9, Title = "Take out trash & recycling bins", Category = "CLEANING", Points = 10, Status = "Done", DueDateText = "Done · Oct 21", UserId = 3, ApartmentId = 1 },
                new Chore { Id = 10, Title = "Mop the kitchen tile floors", Category = "CLEANING", Points = 15, Status = "Done", DueDateText = "Done · Oct 22", UserId = 2, ApartmentId = 1 },
                new Chore { Id = 11, Title = "Restock dish soap and hand sanitizer", Category = "SHOPPING", Points = 5, Status = "Done", DueDateText = "Done · Oct 22", UserId = 2, ApartmentId = 1 },
                new Chore { Id = 12, Title = "Tighten loose kitchen cabinet hinge", Category = "MAINTENANCE", Points = 15, Status = "Done", DueDateText = "Done · Oct 23", UserId = 1, ApartmentId = 1 }
            );

            modelBuilder.Entity<UserApartment>().HasData(
                new UserApartment { UserId = 1, ApartmentId = 1, IsAdmin = true },
                new UserApartment { UserId = 2, ApartmentId = 1, IsAdmin = false },
                new UserApartment { UserId = 3, ApartmentId = 1, IsAdmin = false },
                new UserApartment { UserId = 5, ApartmentId = 1, IsAdmin = false },
                new UserApartment { UserId = 6, ApartmentId = 1, IsAdmin = false },
                new UserApartment { UserId = 7, ApartmentId = 1, IsAdmin = false }
            );
        }
    }
}