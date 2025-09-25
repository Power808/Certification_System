using CertificateManagement.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingManagement.Data;
using TrainingManagement.Models;

namespace TrainingManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendeesController : ControllerBase
    {
        private readonly TrainerDbContext _context;
        private readonly ILogger<AttendeesController> _logger;

        public AttendeesController(TrainerDbContext context, ILogger<AttendeesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/attendees
        [HttpGet]
        public async Task<ActionResult<List<AttendeeDto>>> GetAllAttendees()
        {
            try
            {
                var attendees = await _context.Attendees
                    .AsNoTracking()
                    .Select(a => new AttendeeDto
                    {
                        AttendeesID = a.AttendeesID,
                        Name = a.Name,
                        Surname = a.Surname,
                        PersalNumber = a.PersalNumber,
                        EmailAddress = a.EmailAddress,
                        ContactNumber = a.ContactNumber,
                        SchoolName = a.SchoolName,
                        CoursesID = a.CoursesID,
                        SessionsID = a.SessionsID,
                        DateCreated = a.DateCreated
                    })
                    .OrderBy(a => a.Surname)
                    .ThenBy(a => a.Name)
                    .ToListAsync();

                return Ok(attendees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all attendees");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/attendees/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AttendeeDto>> GetAttendee(Guid id)
        {
            try
            {
                var attendee = await _context.Attendees
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.AttendeesID == id);

                if (attendee == null)
                {
                    _logger.LogWarning("Attendee {id} not found", id);
                    return NotFound($"Attendee {id} not found.");
                }

                var attendeeDto = new AttendeeDto
                {
                    AttendeesID = attendee.AttendeesID,
                    Name = attendee.Name,
                    Surname = attendee.Surname,
                    PersalNumber = attendee.PersalNumber,
                    EmailAddress = attendee.EmailAddress,
                    ContactNumber = attendee.ContactNumber,
                    SchoolName = attendee.SchoolName,
                    CoursesID = attendee.CoursesID,
                    SessionsID = attendee.SessionsID,
                    DateCreated = attendee.DateCreated
                };

                return Ok(attendeeDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching attendee {id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/attendees
        [HttpPost]
        public async Task<ActionResult<AttendeeDto>> CreateAttendee([FromBody] AttendeeDto attendeeDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(attendeeDto.Name) ||
                    string.IsNullOrWhiteSpace(attendeeDto.Surname) ||
                    string.IsNullOrWhiteSpace(attendeeDto.PersalNumber) ||
                    string.IsNullOrWhiteSpace(attendeeDto.ContactNumber) ||
                    string.IsNullOrWhiteSpace(attendeeDto.SchoolName))
                {
                    return BadRequest("All required fields must be provided.");
                }

                // Check if Persal Number already exists
                var existingAttendee = await _context.Attendees
                    .FirstOrDefaultAsync(a => a.PersalNumber == attendeeDto.PersalNumber);

                if (existingAttendee != null)
                {
                    return BadRequest("An attendee with this Persal Number already exists.");
                }

                var attendee = new Attendees
                {
                    AttendeesID = Guid.NewGuid(),
                    Name = attendeeDto.Name.Trim(),
                    Surname = attendeeDto.Surname.Trim(),
                    PersalNumber = attendeeDto.PersalNumber.Trim(),
                    EmailAddress = attendeeDto.EmailAddress?.Trim() ?? string.Empty,
                    ContactNumber = attendeeDto.ContactNumber.Trim(),
                    SchoolName = attendeeDto.SchoolName.Trim(),
                    CoursesID = attendeeDto.CoursesID,
                    SessionsID = attendeeDto.SessionsID,
                    DateCreated = DateTime.UtcNow
                };

                _context.Attendees.Add(attendee);
                await _context.SaveChangesAsync();

                var resultDto = new AttendeeDto
                {
                    AttendeesID = attendee.AttendeesID,
                    Name = attendee.Name,
                    Surname = attendee.Surname,
                    PersalNumber = attendee.PersalNumber,
                    EmailAddress = attendee.EmailAddress,
                    ContactNumber = attendee.ContactNumber,
                    SchoolName = attendee.SchoolName,
                    CoursesID = attendee.CoursesID,
                    SessionsID = attendee.SessionsID,
                    DateCreated = attendee.DateCreated
                };

                return CreatedAtAction(nameof(GetAttendee), new { id = attendee.AttendeesID }, resultDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating attendee");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/attendees/{id}
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<AttendeeDto>> UpdateAttendee(Guid id, [FromBody] AttendeeDto attendeeDto)
        {
            try
            {
                var attendee = await _context.Attendees.FirstOrDefaultAsync(a => a.AttendeesID == id);

                if (attendee == null)
                {
                    return NotFound($"Attendee {id} not found.");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if Persal Number is being changed and if it already exists
                if (attendee.PersalNumber != attendeeDto.PersalNumber)
                {
                    var existingAttendee = await _context.Attendees
                        .FirstOrDefaultAsync(a => a.PersalNumber == attendeeDto.PersalNumber && a.AttendeesID != id);

                    if (existingAttendee != null)
                    {
                        return BadRequest("An attendee with this Persal Number already exists.");
                    }
                }

                attendee.Name = attendeeDto.Name.Trim();
                attendee.Surname = attendeeDto.Surname.Trim();
                attendee.PersalNumber = attendeeDto.PersalNumber.Trim();
                attendee.EmailAddress = attendeeDto.EmailAddress?.Trim() ?? string.Empty;
                attendee.ContactNumber = attendeeDto.ContactNumber.Trim();
                attendee.SchoolName = attendeeDto.SchoolName.Trim();
                attendee.CoursesID = attendeeDto.CoursesID;
                attendee.SessionsID = attendeeDto.SessionsID;

                await _context.SaveChangesAsync();

                var resultDto = new AttendeeDto
                {
                    AttendeesID = attendee.AttendeesID,
                    Name = attendee.Name,
                    Surname = attendee.Surname,
                    PersalNumber = attendee.PersalNumber,
                    EmailAddress = attendee.EmailAddress,
                    ContactNumber = attendee.ContactNumber,
                    SchoolName = attendee.SchoolName,
                    CoursesID = attendee.CoursesID,
                    SessionsID = attendee.SessionsID,
                    DateCreated = attendee.DateCreated
                };

                return Ok(resultDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating attendee {id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/attendees/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteAttendee(Guid id)
        {
            try
            {
                var attendee = await _context.Attendees.FirstOrDefaultAsync(a => a.AttendeesID == id);

                if (attendee == null)
                {
                    return NotFound($"Attendee {id} not found.");
                }

                _context.Attendees.Remove(attendee);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting attendee {id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}