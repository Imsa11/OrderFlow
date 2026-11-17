
namespace OrderFlow.API.DTOs
{
    public class MesaAdministracionDTO
    {
        public int Id { get; set; }

        public int Numero { get; set; }

        public string Estado { get; set; } = string.Empty;

        public bool Activa { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
