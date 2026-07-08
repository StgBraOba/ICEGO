using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace Application.Interfaces
{
    public interface IEnumerableRoles
    {
        Task<IEnumerable<Roles>> ListarRolesAsync();

        Task<IEnumerable<Roles>> ListarRolesPorNombreAsync(string Buscar);

        Task NuevoRolesAsync(Roles orol);

        Task EditarRolesAsync(Roles orol);

        Task EliminarRolesAsync(int id);
    }
}
