using CertificateManagement.Dtos;

namespace TrainingManagement.Services
{
    public interface IWkHtmlToPdfService
    {
        Task<byte[]> GenerateCertificatePdf(AttendeeDto attendee, CourseDto course, SessionDto session);
        Task<byte[]> GenerateBulkCertificatesPdf(List<AttendeeDto> attendees, CourseDto course, SessionDto session);
    }
}