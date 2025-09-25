using CertificateManagement.Dtos;
using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace TrainingManagement.Services
{
    public class WkHtmlToPdfService : IWkHtmlToPdfService
    {
        private readonly ILogger<WkHtmlToPdfService> _logger;
        private readonly string _wkHtmlToPdfPath;
        private readonly string _tempDirectory;

        public WkHtmlToPdfService(ILogger<WkHtmlToPdfService> logger)
        {
            _logger = logger;
            _wkHtmlToPdfPath = FindWkHtmlToPdfExecutable();
            _tempDirectory = Path.Combine(Path.GetTempPath(), "Certificates");
            Directory.CreateDirectory(_tempDirectory);
        }

        public async Task<byte[]> GenerateCertificatePdf(AttendeeDto attendee, CourseDto course, SessionDto session)
        {
            var htmlContent = GenerateCertificateHtml(attendee, course, session);
            return await ConvertHtmlToPdf(htmlContent, $"Certificate_{attendee.Name}_{attendee.Surname}");
        }

        public async Task<byte[]> GenerateBulkCertificatesPdf(List<AttendeeDto> attendees, CourseDto course, SessionDto session)
        {
            var allHtml = new StringBuilder();

            for (int i = 0; i < attendees.Count; i++)
            {
                allHtml.Append(GenerateCertificateHtml(attendees[i], course, session));

                // Add page break except for the last certificate
                if (i < attendees.Count - 1)
                {
                    allHtml.Append("<div style='page-break-after: always;'></div>");
                }
            }

            return await ConvertHtmlToPdf(allHtml.ToString(), $"BulkCertificates_{course.CourseName}");
        }

        private async Task<byte[]> ConvertHtmlToPdf(string htmlContent, string filePrefix)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff");
            var htmlFileName = Path.Combine(_tempDirectory, $"{filePrefix}_{timestamp}.html");
            var pdfFileName = Path.Combine(_tempDirectory, $"{filePrefix}_{timestamp}.pdf");

            try
            {
                // Write HTML to temporary file
                await File.WriteAllTextAsync(htmlFileName, htmlContent, Encoding.UTF8);

                // Configure wkhtmltopdf arguments
                var arguments = $"--page-size A4 --orientation Landscape --margin-top 10mm --margin-bottom 10mm --margin-left 10mm --margin-right 10mm \"{htmlFileName}\" \"{pdfFileName}\"";

                var processInfo = new ProcessStartInfo
                {
                    FileName = _wkHtmlToPdfPath,
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    WorkingDirectory = _tempDirectory,
                    CreateNoWindow = true
                };

                using var process = new Process { StartInfo = processInfo };

                process.Start();

                var output = await process.StandardOutput.ReadToEndAsync();
                var errorOutput = await process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();

                if (process.ExitCode == 0 && File.Exists(pdfFileName))
                {
                    var pdfBytes = await File.ReadAllBytesAsync(pdfFileName);
                    return pdfBytes;
                }
                else
                {
                    _logger.LogError("wkhtmltopdf failed with exit code {ExitCode}. Error: {Error}", process.ExitCode, errorOutput);
                    throw new Exception($"PDF generation failed: {errorOutput}");
                }
            }
            finally
            {
                // Clean up temporary files
                try
                {
                    if (File.Exists(htmlFileName))
                        File.Delete(htmlFileName);
                    if (File.Exists(pdfFileName))
                        File.Delete(pdfFileName);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to clean up temporary files");
                }
            }
        }

        private string FindWkHtmlToPdfExecutable()
        {
            // Try common installation paths
            var possiblePaths = new[]
            {
                @"C:\Program Files\wkhtmltopdf\bin\wkhtmltopdf.exe",
                @"C:\Program Files (x86)\wkhtmltopdf\bin\wkhtmltopdf.exe",
                "/usr/local/bin/wkhtmltopdf",
                "/usr/bin/wkhtmltopdf",
                "wkhtmltopdf" // Try PATH
            };

            foreach (var path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    _logger.LogInformation("Found wkhtmltopdf at: {Path}", path);
                    return path;
                }
            }

            _logger.LogWarning("wkhtmltopdf not found in common paths, using default path");
            return @"C:\Program Files\wkhtmltopdf\bin\wkhtmltopdf.exe";
        }

        private string GenerateCertificateHtml(AttendeeDto attendee, CourseDto course, SessionDto session)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Certificate - {attendee.Name} {attendee.Surname}</title>
    <style>
        @page {{
            size: A4 landscape;
            margin: 10mm;
        }}
        
        body {{
            margin: 0;
            padding: 0;
            font-family: 'Times New Roman', serif;
            background-color: #ffffff;
            width: 100%;
            height: 100%;
        }}
        
        .certificate-container {{
            width: 100%;
            height: 270mm;
            border: 8px solid #8B4513;
            padding: 30px;
            box-sizing: border-box;
            position: relative;
            background: linear-gradient(45deg, #f8f8f8 0%, #ffffff 100%);
            display: flex;
            flex-direction: column;
            justify-content: space-between;
        }}
        
        .certificate-header {{
            text-align: center;
            margin-bottom: 20px;
        }}
        
        .company-name {{
            font-size: 24px;
            font-weight: bold;
            color: #8B4513;
        }}
        
        .certificate-title {{
            font-size: 48px;
            font-weight: bold;
            color: #8B4513;
            margin: 30px 0 20px 0;
            text-align: center;
            text-decoration: underline;
        }}
        
        .certificate-intro {{
            font-size: 24px;
            text-align: center;
            margin: 20px 0 10px 0;
            color: #333;
        }}
        
        .attendee-name-cert {{
            font-size: 36px;
            font-weight: bold;
            text-align: center;
            color: #8B4513;
            margin: 20px 0;
            text-decoration: underline;
        }}
        
        .attendee-id {{
            font-size: 18px;
            text-align: center;
            margin: 10px 0 30px 0;
            color: #666;
        }}
        
        .course-completion {{
            font-size: 24px;
            text-align: center;
            margin: 30px 0;
            color: #333;
        }}
        
        .certificate-footer {{
            margin-top: auto;
        }}
        
        .bottom-section {{
            display: flex;
            justify-content: space-between;
            align-items: flex-end;
            margin-bottom: 20px;
        }}
        
        .date-section {{
            text-align: center;
            flex: 1;
        }}
        
        .date-value {{
            font-size: 20px;
            font-weight: bold;
            color: #333;
            margin-bottom: 5px;
        }}
        
        .date-line {{
            height: 2px;
            background-color: #333;
            width: 150px;
            margin: 5px auto;
        }}
        
        .date-label {{
            font-size: 16px;
            color: #666;
        }}
        
        .signature-section {{
            text-align: center;
            flex: 1;
        }}
        
        .signature-line {{
            height: 2px;
            background-color: #333;
            width: 200px;
            margin: 5px auto 10px auto;
        }}
        
        .signature-name {{
            font-size: 18px;
            font-weight: bold;
            color: #333;
            margin: 5px 0 2px 0;
        }}
        
        .signature-title {{
            font-size: 14px;
            color: #666;
        }}
        
        .company-details {{
            text-align: center;
            font-size: 12px;
            color: #666;
            border-top: 2px solid #8B4513;
            padding-top: 15px;
        }}
        
        .company-details p {{
            margin: 5px 0;
        }}
    </style>
</head>
<body>
    <div class='certificate-container'>
        <div class='certificate-header'>
            <div class='company-name'>NKQUBELA TECHNOLOGIES</div>
        </div>
        
        <div class='certificate-content'>
            <h1 class='certificate-title'>Certificate of Completion</h1>
            
            <p class='certificate-intro'>This is to certify that</p>
            
            <h2 class='attendee-name-cert'>{attendee.Name.ToUpper()} {attendee.Surname.ToUpper()}</h2>
            
            <p class='attendee-id'>(ID:{attendee.PersalNumber})</p>
            
            <p class='course-completion'>
                Has successfully completed {course.CourseName} short course.
            </p>
        </div>
        
        <div class='certificate-footer'>
            <div class='bottom-section'>
                <div class='date-section'>
                    <div class='date-value'>{session.TrainingDate.ToString("dd MMM yyyy")}</div>
                    <div class='date-line'></div>
                    <div class='date-label'>Date</div>
                </div>
                
                <div class='signature-section'>
                    <div class='signature-line'></div>
                    <div class='signature-name'>Mawethu Sidzamba</div>
                    <div class='signature-title'>Chief Executive Officer</div>
                </div>
            </div>
            
            <div class='company-details'>
                <p>Company Registration: 2002/050668/23 | www.nkqubela.co.za</p>
                <p><strong>SACE PROVIDER NUMBER: PR000001016</strong></p>
            </div>
        </div>
    </div>
</body>
</html>";
        }
    }
}