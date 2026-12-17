namespace PatrulhaBuracos.API.Domain.Entities.DTOs
{
    public class ReverseDTO
    {
        public GeodataDTO? Geodata { get; set; }
        public string? NomeRua { get; set; }
        public string? NomeBairro { get; set; }
        public string? NomeCidade { get; set; }
        public string? NomeEstado { get; set; }
    }
}
