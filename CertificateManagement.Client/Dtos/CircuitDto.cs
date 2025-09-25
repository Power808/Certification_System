namespace CertificateManagement.Client.Dtos
{
    public class CircuitDto
    {
        public Guid CircuitsID { get; set; }
        public Guid DistrictsID { get; set; }
        public string CircuitName { get; set; } = string.Empty;
    }
}
