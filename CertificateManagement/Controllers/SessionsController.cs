using CertificateManagement.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingManagement.Data;
using TrainingManagement.Models;

namespace TrainingManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly TrainerDbContext _context;
        private readonly ILogger<SessionsController> _logger;

        public SessionsController(TrainerDbContext context, ILogger<SessionsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/sessions
        [HttpGet]
        public async Task<ActionResult<List<SessionDto>>> Get()
        {
            var sessions = await _context.Sessions
                .AsNoTracking()
                .Include(s => s.Districts)
                .Include(s => s.Circuits)
                .Include(s => s.SessionCourses)
                    .ThenInclude(sc => sc.Courses)
                .ToListAsync();

            var result = sessions.Select(MapToSessionDto).ToList();
            return Ok(result);
        }

        // GET: api/sessions/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<SessionDto>> GetById(Guid id)
        {
            var session = await _context.Sessions
                .AsNoTracking()
                .Include(s => s.Districts)
                .Include(s => s.Circuits)
                .Include(s => s.SessionCourses)
                    .ThenInclude(sc => sc.Courses)
                .FirstOrDefaultAsync(s => s.SessionsID == id);

            if (session == null) return NotFound();

            return Ok(MapToSessionDto(session));
        }

        // GET: api/sessions/{id}/courses
        [HttpGet("{id:guid}/courses")]
        public async Task<ActionResult<List<CourseDto>>> GetSessionCourses(Guid id)
        {
            if (!await _context.Sessions.AnyAsync(s => s.SessionsID == id))
                return NotFound($"Session {id} not found.");

            var sessionCourses = await _context.SessionCourses
                .AsNoTracking()
                .Where(sc => sc.SessionsID == id)
                .Include(sc => sc.Courses)
                .Select(sc => new CourseDto
                {
                    CoursesID = sc.CoursesID,
                    CourseName = sc.Courses.CourseName
                })
                .ToListAsync();

            return Ok(sessionCourses);
        }

        // GET: api/sessions/{sessionId}/attendees
        [HttpGet("{sessionId:guid}/attendees")]
        public async Task<ActionResult<IEnumerable<AttendeeDto>>> GetSessionAttendees(Guid sessionId)
        {
            _logger.LogInformation("Fetching all attendees for session {sessionId}", sessionId);

            if (!await _context.Sessions.AnyAsync(s => s.SessionsID == sessionId))
            {
                _logger.LogWarning("Session {sessionId} not found", sessionId);
                return NotFound($"Session {sessionId} not found.");
            }

            var attendees = await _context.Attendees
                .AsNoTracking()
                .Where(a => a.SessionsID == sessionId)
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

            _logger.LogInformation("Found {count} attendees for session {sessionId}", attendees.Count, sessionId);

            return Ok(attendees);
        }

        // NEW: GET: api/sessions/{sessionId}/courses/{courseId}/attendees
        [HttpGet("{sessionId:guid}/courses/{courseId:guid}/attendees")]
        public async Task<ActionResult<IEnumerable<AttendeeDto>>> GetSessionCourseAttendees(Guid sessionId, Guid courseId)
        {
            try
            {
                _logger.LogInformation("Fetching attendees for session {sessionId} and course {courseId}", sessionId, courseId);

                if (!await _context.Sessions.AnyAsync(s => s.SessionsID == sessionId))
                {
                    _logger.LogWarning("Session {sessionId} not found", sessionId);
                    return NotFound($"Session {sessionId} not found.");
                }

                if (!await _context.Courses.AnyAsync(c => c.CoursesID == courseId))
                {
                    _logger.LogWarning("Course {courseId} not found", courseId);
                    return NotFound($"Course {courseId} not found.");
                }

                var attendees = await _context.Attendees
                    .AsNoTracking()
                    .Where(a => a.SessionsID == sessionId && a.CoursesID == courseId)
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

                _logger.LogInformation("Found {count} attendees for session {sessionId} and course {courseId}",
                    attendees.Count, sessionId, courseId);

                return Ok(attendees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching attendees for session {sessionId} and course {courseId}", sessionId, courseId);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/sessions
        [HttpPost]
        public async Task<ActionResult<SessionDto>> Create([FromBody] SessionDto dto)
        {
            if (dto == null) return BadRequest();

            var session = new Sessions
            {
                SessionsID = Guid.NewGuid(),
                Venue = dto.Venue ?? string.Empty,
                TrainingDate = dto.TrainingDate,
                DistrictsID = dto.DistrictsID,
                CircuitsID = dto.CircuitsID
            };

            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();

            // Add initial courses if provided
            if (dto.Courses != null)
            {
                foreach (var c in dto.Courses.Where(c => c.CoursesID != Guid.Empty))
                {
                    if (await _context.Courses.AnyAsync(x => x.CoursesID == c.CoursesID))
                    {
                        _context.SessionCourses.Add(new SessionCourses
                        {
                            SessionCourseID = Guid.NewGuid(),
                            SessionsID = session.SessionsID,
                            CoursesID = c.CoursesID
                        });
                    }
                }
                await _context.SaveChangesAsync();
            }

            return await GetById(session.SessionsID);
        }

        // PUT: api/sessions/{id}
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<SessionDto>> Update(Guid id, [FromBody] SessionDto dto)
        {
            var session = await _context.Sessions
                .Include(s => s.SessionCourses)
                .FirstOrDefaultAsync(s => s.SessionsID == id);

            if (session == null) return NotFound();

            session.Venue = dto.Venue ?? string.Empty;
            session.TrainingDate = dto.TrainingDate;
            session.DistrictsID = dto.DistrictsID;
            session.CircuitsID = dto.CircuitsID;

            if (dto.Courses != null)
            {
                _context.SessionCourses.RemoveRange(session.SessionCourses);
                foreach (var c in dto.Courses.Where(c => c.CoursesID != Guid.Empty))
                {
                    if (await _context.Courses.AnyAsync(x => x.CoursesID == c.CoursesID))
                    {
                        _context.SessionCourses.Add(new SessionCourses
                        {
                            SessionCourseID = Guid.NewGuid(),
                            SessionsID = session.SessionsID,
                            CoursesID = c.CoursesID
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            return await GetById(session.SessionsID);
        }

        // DELETE: api/sessions/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var session = await _context.Sessions
                .Include(s => s.SessionCourses)
                .FirstOrDefaultAsync(s => s.SessionsID == id);

            if (session == null) return NotFound();

            _context.SessionCourses.RemoveRange(session.SessionCourses);
            _context.Sessions.Remove(session);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Helper method to map Sessions entity to DTO
        private static SessionDto MapToSessionDto(Sessions s)
        {
            return new SessionDto
            {
                SessionsID = s.SessionsID,
                Venue = s.Venue,
                TrainingDate = s.TrainingDate,
                DistrictsID = s.DistrictsID,
                DistrictName = s.Districts?.DistrictName ?? string.Empty,
                CircuitsID = s.CircuitsID,
                CircuitName = s.Circuits?.CircuitName ?? string.Empty,
                Courses = s.SessionCourses?.Select(sc => new CourseDto
                {
                    CoursesID = sc.CoursesID,
                    CourseName = sc.Courses?.CourseName ?? string.Empty
                }).ToList() ?? new List<CourseDto>()
            };
        }
    }
}
