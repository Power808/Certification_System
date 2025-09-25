using CertificateManagement.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingManagement.Data;
using TrainingManagement.Dtos;
using TrainingManagement.Models;

namespace TrainingManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CircuitsController : ControllerBase
    {
        private readonly TrainerDbContext _context;
        public CircuitsController(TrainerDbContext context) => _context = context;

        [HttpGet("{districtId:guid}")]
        public async Task<ActionResult<List<CircuitDto>>> GetByDistrict(Guid districtId)
        {
            var circuits = await _context.Circuits
                .AsNoTracking()
                .Where(c => c.DistrictsID == districtId)
                .Select(c => new CircuitDto
                {
                    CircuitsID = c.CircuitsID,
                    DistrictID = c.DistrictsID,
                    CircuitName = c.CircuitName
                }).ToListAsync();

            return Ok(circuits);
        }

        [HttpGet]
        public async Task<ActionResult<List<CircuitDto>>> GetAll()
        {
            var circuits = await _context.Circuits
                .AsNoTracking()
                .Select(c => new CircuitDto
                {
                    CircuitsID = c.CircuitsID,
                    DistrictID = c.DistrictsID,
                    CircuitName = c.CircuitName
                }).ToListAsync();

            return Ok(circuits);
        }

        [HttpPost]
        public async Task<ActionResult<CircuitDto>> Create([FromBody] CircuitDto dto)
        {
            var circuit = new Circuits
            {
                DistrictsID = dto.DistrictID,
                CircuitName = dto.CircuitName ?? string.Empty
            };

            _context.Circuits.Add(circuit);
            await _context.SaveChangesAsync();

            return Ok(new CircuitDto
            {
                CircuitsID = circuit.CircuitsID,
                DistrictID = circuit.DistrictsID,
                CircuitName = circuit.CircuitName
            });
        }
    }
}
