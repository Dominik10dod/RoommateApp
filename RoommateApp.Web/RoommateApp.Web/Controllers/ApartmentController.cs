using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoommateApp.Bll.DTOs;
using RoommateApp.Bll.Services;
using Microsoft.AspNetCore.SignalR;
using RoommateApp.Web.Hubs;

namespace RoommateApp.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApartmentController : ControllerBase
    {
        private readonly ApartmentService _apartmentService;
        private readonly IHubContext<ChoreHub> _hubContext;

        public ApartmentController(ApartmentService apartmentService, IHubContext<ChoreHub> hubContext)
        {
            _apartmentService = apartmentService;
            _hubContext = hubContext;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApartmentDto>> GetApartment(int id)
        {
            var apt = await _apartmentService.GetApartmentByIdAsync(id);
            if (apt == null) return NotFound();
            return Ok(apt);
        }

        [HttpPut]
        public async Task<ActionResult<ApartmentDto>> UpdateApartment([FromBody] ApartmentDto dto)
        {
            var updated = await _apartmentService.UpdateApartmentAsync(dto);
            if (updated == null) return NotFound();

            await _hubContext.Clients
                .Group($"apartment_{dto.Id}")
                .SendAsync("BoardUpdated", dto.Id);

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApartment(int id)
        {
            var success = await _apartmentService.DeleteApartmentAsync(id);
            if (!success) return NotFound("A megadott szoba nem található.");

            await _hubContext.Clients
                .Group($"apartment_{id}")
                .SendAsync("BoardUpdated", id);

            return NoContent();
        }

        [HttpGet("{id}/categories")]
        public async Task<ActionResult<List<CategoryDto>>> GetApartmentCategories(int id)
        {
            var categories = await _apartmentService.GetCategoriesByApartmentAsync(id);
            return Ok(categories);
        }

        [HttpPost("{id}/categories")]
        public async Task<ActionResult<CategoryDto>> AddApartmentCategory(int id, [FromBody] CategoryDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("A kategória neve nem lehet üres.");

            var saved = await _apartmentService.AddCategoryToApartmentAsync(id, dto);

            await _hubContext.Clients
                .Group($"apartment_{id}")
                .SendAsync("BoardUpdated", id);

            return Ok(saved);
        }

        [HttpPut("{id}/columns")]
        public async Task<IActionResult> UpdateColumns(int id, [FromBody] List<string> columns)
        {
            var success = await _apartmentService.UpdateCustomColumnsAsync(id, columns);
            if (!success) return NotFound();

            await _hubContext.Clients
                .Group($"apartment_{id}")
                .SendAsync("BoardUpdated", id);

            return NoContent();
        }
    }
}