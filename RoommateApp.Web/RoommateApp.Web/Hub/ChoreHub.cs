using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RoommateApp.Db.Context;

namespace RoommateApp.Web.Hubs;

public class ChoreHub : Hub
{
    private readonly AppDbContext _context;

    public ChoreHub(AppDbContext context)
    {
        _context = context;
    }

    public async Task JoinApartmentGroup(int apartmentId, int userId)
    {
        var isMember = await _context.UserApartments
            .AnyAsync(ua => ua.ApartmentId == apartmentId && ua.UserId == userId);

        if (!isMember)
        {
            throw new HubException("The user is not a member of this apartment.");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, $"apartment_{apartmentId}");
    }

    public async Task LeaveApartmentGroup(int apartmentId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"apartment_{apartmentId}");
    }
}