using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using RoommateApp.Bll.DTOs;
using RoommateApp.Bll.Services;
using RoommateApp.Web.Hubs;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace RoommateApp.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChoresController : ControllerBase
    {
        private readonly ChoreService _choreService;
        private readonly IHubContext<ChoreHub> _hubContext;

        public ChoresController(ChoreService choreService, IHubContext<ChoreHub> hubContext)
        {
            _choreService = choreService;
            _hubContext = hubContext;
        }

        [HttpGet("apartment/{apartmentId}")]
        public async Task<ActionResult<List<ChoreDto>>> GetChoresByApartment(int apartmentId)
        {
            var chores = await _choreService.GetChoresByApartmentAsync(apartmentId);
            return Ok(chores);
        }

        [HttpGet("categories")]
        public async Task<ActionResult<List<string>>> GetCategories()
        {
            var categories = await _choreService.GetCategoriesAsync();
            return Ok(categories);
        }

        [HttpPost]
        public async Task<ActionResult<ChoreDto>> CreateChore([FromBody] CreateChoreDto dto)
        {
            var chore = await _choreService.CreateChoreAsync(dto);
            await _hubContext.Clients
                .Group($"apartment_{chore.ApartmentId}")
                .SendAsync("BoardUpdated", chore.ApartmentId);
            return Ok(chore);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateChore(int id, [FromBody] UpdateChoreDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var apartmentId = await _choreService.UpdateChoreStatusAsync(dto);
            if (apartmentId == null) return NotFound();

            await _hubContext.Clients
                .Group($"apartment_{apartmentId}")
                .SendAsync("BoardUpdated", apartmentId.Value);

            return Ok();
        }
    }
}