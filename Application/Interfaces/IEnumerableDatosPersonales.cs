using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace Application.Interfaces
{
    public interface IEnumerableDatosPersonales
    {
        Task<IEnumerable<DatosPersonales>> ListarDatosPersonalesAsync();

        Task<IEnumerable<DatosPersonales>> ListarDatosPersonalesPorNombreAsync(string Buscar);

        Task NuevoDatosPersonalesAsync(DatosPersonales oDatosPersonales);

        Task EditarDatosPersonalesAsync(DatosPersonales oDatosPersonales);

        Task EliminarDatosPersonalesAsync(int id);
    }
}
