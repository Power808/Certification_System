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
    public class SchoolsController : ControllerBase
    {
        private readonly TrainerDbContext _context;
        public SchoolsController(TrainerDbContext context) => _context = context;

        [HttpGet("{circuitId:guid}")] // Added guid constraint
        public async Task<ActionResult<List<SchoolDto>>> GetByCircuit(Guid circuitId) // Changed int to Guid
        {
            var schools = await _context.Schools
                .AsNoTracking()
                .Where(s => s.CircuitsID == circuitId) // Now compares Guid to Guid
                .Select(s => new SchoolDto
                {
                    SchoolsID = s.SchoolsID,
                    CircuitsID = s.CircuitsID,
                    SchoolName = s.SchoolName,
                    EmisNumber = s.EmisNumber
                }).ToListAsync();
            return Ok(schools);
        }

        [HttpGet]
        public async Task<ActionResult<List<SchoolDto>>> GetAll()
        {
            var schools = await _context.Schools
                .AsNoTracking()
                .Select(s => new SchoolDto
                {
                    SchoolsID = s.SchoolsID,
                    CircuitsID = s.CircuitsID,
                    SchoolName = s.SchoolName,
                    EmisNumber = s.EmisNumber
                }).ToListAsync();
            return Ok(schools);
        }

        [HttpPost]
        public async Task<ActionResult<SchoolDto>> Create([FromBody] SchoolDto dto)
        {
            var school = new Schools
            {
                SchoolsID = Guid.NewGuid(), // Generate new GUID for the school
                CircuitsID = dto.CircuitsID,
                SchoolName = dto.SchoolName ?? string.Empty,
                EmisNumber = dto.EmisNumber ?? string.Empty
            };
            _context.Schools.Add(school);
            await _context.SaveChangesAsync();
            return Ok(new SchoolDto
            {
                SchoolsID = school.SchoolsID,
                CircuitsID = school.CircuitsID,
                SchoolName = school.SchoolName,
                EmisNumber = school.EmisNumber
            });
        }
    }
}