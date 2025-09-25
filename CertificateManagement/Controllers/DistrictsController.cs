using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingManagement.Data;
using TrainingManagement.Dtos;
using TrainingManagement.Models;

namespace TrainingManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistrictsController : ControllerBase
    {
        private readonly TrainerDbContext _context;
        public DistrictsController(TrainerDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<List<DistrictDto>>> Get()
        {
            var districts = await _context.Districts
                .AsNoTracking()
                .Select(d => new DistrictDto
                {
                    DistrictsID = d.DistrictsID,
                    DistrictName = d.DistrictName
                }).ToListAsync();

            return Ok(districts);
        }

        [HttpPost]
        public async Task<ActionResult<DistrictDto>> Create([FromBody] DistrictDto dto)
        {
            var district = new Districts
            {
                DistrictName = dto.DistrictName ?? string.Empty
            };

            _context.Districts.Add(district);
            await _context.SaveChangesAsync();

            return Ok(new DistrictDto
            {
                DistrictsID = district.DistrictsID,
                DistrictName = district.DistrictName
            });
        }
    }
}

