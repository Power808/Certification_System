namespace CertificateManagement.Dtos
{
    public class CircuitDto
    {
        public Guid CircuitsID { get; set; }
        public Guid DistrictID { get; set; }
        public string CircuitName { get; set; } = string.Empty;
    }
}
