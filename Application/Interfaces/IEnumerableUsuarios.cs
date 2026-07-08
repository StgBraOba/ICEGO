using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IEnumerableUsuarios
    {
        Task<IEnumerable<Usuarios>> ListarUsuariosAsync();

        Task<IEnumerable<Usuarios>> ListarUsuariosPorNombreAsync(string Buscar);

        Task NuevoUsuariosAsync(Usuarios ousuario);

        Task EditarUsuariosAsync(Usuarios ousuario);

        Task EliminarUsuariosAsync(int id);
    }
}
