namespace CertificateManagement.Client.Dtos
{
            public class SchoolDto
        {
            public Guid SchoolsID { get; set; }
            public Guid CircuitsID { get; set; }
            public string SchoolName { get; set; } = string.Empty;
            public string EmisNumber { get; set; } = string.Empty;
        }
}

