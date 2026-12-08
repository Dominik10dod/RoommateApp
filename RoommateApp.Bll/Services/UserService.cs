using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RoommateApp.Bll.DTOs;
using RoommateApp.Db.Context;
using RoommateApp.Db.Entities;

namespace RoommateApp.Bll.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public UserService(AppDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<UserDto?> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return null;

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!isPasswordValid) return null;

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email ?? string.Empty
            };
        }

        public async Task<UserDto?> RegisterAsync(RegisterDto dto)
        {
            var user = new User
            {
                Name = dto.Name,
                UserName = dto.Email,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Regisztrációs hiba: {errors}");
            }

            var testRoomExists = await _context.Apartments.AnyAsync(a => a.Id == 1);
            if (testRoomExists)
            {
                _context.UserApartments.Add(new UserApartment
                {
                    UserId = user.Id,
                    ApartmentId = 1,
                    IsAdmin = true
                });
                await _context.SaveChangesAsync();
            }

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email ?? string.Empty
            };
        }

        public async Task<List<UserDto>> GetUsersByApartmentAsync(int apartmentId)
        {
            return await _context.UserApartments
                .Include(ua => ua.User)
                .Where(ua => ua.ApartmentId == apartmentId)
                .Select(ua => new UserDto
                {
                    Id = ua.User.Id,
                    Name = ua.User.Name,
                    Email = ua.User.Email ?? string.Empty,
                    IsAdmin = ua.IsAdmin
                })
                .ToListAsync();
        }

        public async Task<bool> RemoveUserFromApartmentAsync(int apartmentId, int userId)
        {
            var membership = await _context.UserApartments
                .FirstOrDefaultAsync(ua => ua.ApartmentId == apartmentId && ua.UserId == userId);

            if (membership == null) return false;

            _context.UserApartments.Remove(membership);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ApartmentDto>> GetUserApartmentsAsync(int userId)
        {
            return await _context.UserApartments
                .Where(ua => ua.UserId == userId)
                .Select(ua => new ApartmentDto
                {
                    Id = ua.Apartment.Id,
                    Name = ua.Apartment.Name,
                    RewardThreshold = ua.Apartment.RewardThreshold,
                    RewardDescription = ua.Apartment.RewardDescription,
                    ResetSchedule = ua.Apartment.ResetSchedule,
                    InviteCode = ua.Apartment.InviteCode
                })
                .ToListAsync();
        }

        public async Task<ApartmentDto> CreateApartmentForUserAsync(int userId, string roomName)
        {
            var apartment = new Apartment
            {
                Name = roomName,
                RewardThreshold = 5000,
                ResetSchedule = "Sunday 12:00 AM",
                InviteCode = Guid.NewGuid().ToString().Substring(0, 8).ToUpper()
            };

            _context.Apartments.Add(apartment);
            await _context.SaveChangesAsync();

            var userApartment = new UserApartment
            {
                UserId = userId,
                ApartmentId = apartment.Id,
                IsAdmin = true
            };

            _context.UserApartments.Add(userApartment);
            await _context.SaveChangesAsync();

            return new ApartmentDto
            {
                Id = apartment.Id,
                Name = apartment.Name,
                RewardThreshold = apartment.RewardThreshold,
                RewardDescription = apartment.RewardDescription,
                ResetSchedule = apartment.ResetSchedule,
                InviteCode = apartment.InviteCode
            };
        }

        public async Task<bool> JoinApartmentByCodeAsync(int userId, string inviteCode)
        {
            var apartment = await _context.Apartments.FirstOrDefaultAsync(a => a.InviteCode == inviteCode);
            if (apartment == null) return false;

            bool alreadyInRoom = await _context.UserApartments
                .AnyAsync(ua => ua.UserId == userId && ua.ApartmentId == apartment.Id);

            if (alreadyInRoom) return true;

            _context.UserApartments.Add(new UserApartment
            {
                UserId = userId,
                ApartmentId = apartment.Id,
                IsAdmin = false
            });

            await _context.SaveChangesAsync();
            return true;
        }
    }
}