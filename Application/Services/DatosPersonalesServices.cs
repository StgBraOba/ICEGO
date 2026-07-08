using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTos;
using Application.Interfaces;
using Domain;

namespace Application.Services
{
    public class DatosPersonalesServices
    {
        private readonly IEnumerableDatosPersonales _repository;
        //_reposoroty
        public DatosPersonalesServices(IEnumerableDatosPersonales repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<DatosPersonalesDTos>> ListarDatosPersonales()
        {
            var listar = await _repository.ListarDatosPersonalesAsync();

            return listar.Select(r => new DatosPersonalesDTos
            {
                ID_Dato_personal = r.ID_Dato_personal,
                Primer_nombre = r.Primer_nombre,
                Segundo_nombre = r.Segundo_nombre,
                Primer_apellido = r.Primer_apellido,
                Segundo_apellido = r.Segundo_apellido,
                Fecha_Cumpleanos = r.Fecha_Cumpleanos,
                Edad = r.Edad,
                Departamento = r.Departamento,
                Ubicacion = r.Ubicacion,
                Fecha_Creacion = r.Fecha_Creacion,
                Fecha_Modificacion = r.Fecha_Modificacion
            });
        }


        public async Task<IEnumerable<DatosPersonalesDTos>> ListarPorNombre(string Buscar)
        {
            if (string.IsNullOrWhiteSpace(Buscar))
                return Enumerable.Empty<DatosPersonalesDTos>();

            var listar = await _repository.ListarDatosPersonalesPorNombreAsync(Buscar);
            return listar.Select(r => new DatosPersonalesDTos
            {
                ID_Dato_personal = r.ID_Dato_personal,
                Primer_nombre = r.Primer_nombre,
                Segundo_nombre = r.Segundo_nombre,
                Primer_apellido = r.Primer_apellido,
                Segundo_apellido = r.Segundo_apellido,
                Fecha_Cumpleanos = r.Fecha_Cumpleanos,
                Edad = r.Edad,
                Departamento = r.Departamento,
                Ubicacion = r.Ubicacion,
                Fecha_Creacion = r.Fecha_Creacion,
                Fecha_Modificacion = r.Fecha_Modificacion
            });

        }

        //Metodo Insertar

        public async Task NuevoDatosPersonales(DatosPersonalesDTos dto)
        {
            var oDatosPersonales = new DatosPersonales
            {

                ID_Dato_personal = dto.ID_Dato_personal,
                Primer_nombre = dto.Primer_nombre,
                Segundo_nombre = dto.Segundo_nombre,
                Primer_apellido = dto.Primer_apellido,
                Segundo_apellido = dto.Segundo_apellido,
                Fecha_Cumpleanos = dto.Fecha_Cumpleanos,
                Edad = dto.Edad,
                Departamento = dto.Departamento,
                Ubicacion = dto.Ubicacion,
                Fecha_Creacion = dto.Fecha_Creacion,
                Fecha_Modificacion = dto.Fecha_Modificacion

            };

            await _repository.NuevoDatosPersonalesAsync(oDatosPersonales);
        }

        //Metodo Editar
        public async Task EditarDatosPersonales(DatosPersonalesDTos dto)
        {
            var oDatosPersonales = new DatosPersonales
            {
                ID_Dato_personal = dto.ID_Dato_personal,
                Primer_nombre = dto.Primer_nombre,
                Segundo_nombre = dto.Segundo_nombre,
                Primer_apellido = dto.Primer_apellido,
                Segundo_apellido = dto.Segundo_apellido,
                Fecha_Cumpleanos = dto.Fecha_Cumpleanos,
                Edad = dto.Edad,
                Departamento = dto.Departamento,
                Ubicacion = dto.Ubicacion,
                Fecha_Creacion = dto.Fecha_Creacion,
                Fecha_Modificacion = dto.Fecha_Modificacion
            };

            await _repository.EditarDatosPersonalesAsync(oDatosPersonales);
        }

        //Metodo Eliminar
        public async Task EliminarDatosPersonales(int id)
        {
            await _repository.EliminarDatosPersonalesAsync(id);
        }
    }
}
