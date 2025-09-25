using CertificateManagement.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingManagement.Data;
using TrainingManagement.Services;
using System.IO.Compression;

namespace TrainingManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CertificateController : ControllerBase
    {
        private readonly TrainerDbContext _context;
        private readonly IWkHtmlToPdfService _pdfService;
        private readonly ILogger<CertificateController> _logger;

        public CertificateController(TrainerDbContext context, IWkHtmlToPdfService pdfService, ILogger<CertificateController> logger)
        {
            _context = context;
            _pdfService = pdfService;
            _logger = logger;
        }

        // Test endpoint
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("Certificate controller is working with WkHtmlToPdf!");
        }

        // GET: api/certificate/download/{sessionId}/{courseId}/{attendeeId}
        [HttpGet("download/{sessionId:guid}/{courseId:guid}/{attendeeId:guid}")]
        public async Task<IActionResult> DownloadSingleCertificate(Guid sessionId, Guid courseId, Guid attendeeId)
        {
            try
            {
                _logger.LogInformation("Download request for Session: {sessionId}, Course: {courseId}, Attendee: {attendeeId}",
                    sessionId, courseId, attendeeId);

                // Get the attendee
                var attendee = await _context.Attendees
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.AttendeesID == attendeeId && a.SessionsID == sessionId && a.CoursesID == courseId);

                if (attendee == null)
                {
                    return NotFound("Attendee not found");
                }

                // Get the session
                var session = await _context.Sessions
                    .AsNoTracking()
                    .Include(s => s.Districts)
                    .Include(s => s.Circuits)
                    .FirstOrDefaultAsync(s => s.SessionsID == sessionId);

                if (session == null)
                {
                    return NotFound("Session not found");
                }

                // Get the course
                var course = await _context.Courses
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CoursesID == courseId);

                if (course == null)
                {
                    return NotFound("Course not found");
                }

                // Create DTOs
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

                var sessionDto = new SessionDto
                {
                    SessionsID = session.SessionsID,
                    Venue = session.Venue,
                    TrainingDate = session.TrainingDate,
                    DistrictsID = session.DistrictsID,
                    DistrictName = session.Districts?.DistrictName ?? string.Empty,
                    CircuitsID = session.CircuitsID,
                    CircuitName = session.Circuits?.CircuitName ?? string.Empty
                };

                var courseDto = new CourseDto
                {
                    CoursesID = course.CoursesID,
                    CourseName = course.CourseName
                };

                // Generate PDF using wkhtmltopdf
                var pdfBytes = await _pdfService.GenerateCertificatePdf(attendeeDto, courseDto, sessionDto);

                var fileName = $"Certificate_{SanitizeFileName(attendee.Name)}_{SanitizeFileName(attendee.Surname)}.pdf";

                Response.Headers.Append("Content-Disposition", $"attachment; filename=\"{fileName}\"");
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating certificate for attendee {attendeeId}", attendeeId);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/certificate/bulk-download/{sessionId}/{courseId}
        [HttpGet("bulk-download/{sessionId:guid}/{courseId:guid}")]
        public async Task<IActionResult> DownloadBulkCertificates(Guid sessionId, Guid courseId)
        {
            try
            {
                _logger.LogInformation("Bulk download request for Session: {sessionId}, Course: {courseId}", sessionId, courseId);

                // Get all attendees for the session and course
                var attendees = await _context.Attendees
                    .AsNoTracking()
                    .Where(a => a.SessionsID == sessionId && a.CoursesID == courseId)
                    .OrderBy(a => a.Surname)
                    .ThenBy(a => a.Name)
                    .ToListAsync();

                if (!attendees.Any())
                {
                    return NotFound("No attendees found for this session and course");
                }

                // Get session and course
                var session = await _context.Sessions
                    .AsNoTracking()
                    .Include(s => s.Districts)
                    .Include(s => s.Circuits)
                    .FirstOrDefaultAsync(s => s.SessionsID == sessionId);

                var course = await _context.Courses
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CoursesID == courseId);

                if (session == null || course == null)
                {
                    return NotFound("Session or course not found");
                }

                // Create DTOs
                var sessionDto = new SessionDto
                {
                    SessionsID = session.SessionsID,
                    Venue = session.Venue,
                    TrainingDate = session.TrainingDate,
                    DistrictsID = session.DistrictsID,
                    DistrictName = session.Districts?.DistrictName ?? string.Empty,
                    CircuitsID = session.CircuitsID,
                    CircuitName = session.Circuits?.CircuitName ?? string.Empty
                };

                var courseDto = new CourseDto
                {
                    CoursesID = course.CoursesID,
                    CourseName = course.CourseName
                };

                var attendeeDtos = attendees.Select(a => new AttendeeDto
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
                }).ToList();

                // Create ZIP file with individual PDFs
                var zipBytes = await CreateZipWithCertificates(attendeeDtos, courseDto, sessionDto);
                var zipFileName = $"Certificates_{SanitizeFileName(course.CourseName)}_{session.TrainingDate:yyyy-MM-dd}.zip";

                Response.Headers.Append("Content-Disposition", $"attachment; filename=\"{zipFileName}\"");
                return File(zipBytes, "application/zip", zipFileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating bulk certificates for session {sessionId} and course {courseId}", sessionId, courseId);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        private async Task<byte[]> CreateZipWithCertificates(List<AttendeeDto> attendees, CourseDto course, SessionDto session)
        {
            using var memoryStream = new MemoryStream();

            using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var attendee in attendees)
                {
                    try
                    {
                        // Generate PDF for this attendee
                        var pdfBytes = await _pdfService.GenerateCertificatePdf(attendee, course, session);

                        // Create safe filename
                        var safeFileName = $"Certificate_{SanitizeFileName(attendee.Name)}_{SanitizeFileName(attendee.Surname)}.pdf";

                        // Add to ZIP
                        var entry = archive.CreateEntry(safeFileName, CompressionLevel.Optimal);
                        using var entryStream = entry.Open();
                        await entryStream.WriteAsync(pdfBytes, 0, pdfBytes.Length);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to generate certificate for attendee {attendeeId}", attendee.AttendeesID);
                        // Continue with other certificates even if one fails
                    }
                }
            }

            return memoryStream.ToArray();
        }

        private static string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "Unknown";

            // Remove invalid filename characters
            var invalidChars = Path.GetInvalidFileNameChars();
            foreach (var invalidChar in invalidChars)
            {
                fileName = fileName.Replace(invalidChar, '_');
            }

            // Replace spaces and other problematic characters
            return fileName.Replace(" ", "_").Replace("/", "-").Replace("\\", "-");
        }
    }
}