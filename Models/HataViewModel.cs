namespace BiartBiPortal.Models
{
    public class HataViewModel
    {
        public string? IstekId { get; set; }

        public bool IstekIdGoster => !string.IsNullOrEmpty(IstekId);
    }
}
