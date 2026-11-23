
namespace OrderFlow.Web.Models
{
    public class MesaAdministracionViewModel
    {
        public int Id { get; set; }

        public int Numero { get; set; }

        public string Estado { get; set; } = string.Empty;

        public bool Activa { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}