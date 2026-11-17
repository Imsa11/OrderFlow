
using OrderFlow.API.Models;

namespace OrderFlow.API.Interfaces
{
    public interface IJwtService
    {
        string GenerarToken(Usuario usuario);
    }
}
