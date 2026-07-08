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
    public class RolesServices
    {
        private readonly IEnumerableRoles _repository;
        //_reposoroty
        public RolesServices(IEnumerableRoles repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<RolesDTos>> ListarRol()
        {
            var listar = await _repository.ListarRolesAsync();

            return listar.Select(r => new RolesDTos
            {
                ID_Rol = r.ID_Rol,
                Rol = r.Rol,
                Descripcion = r.Descripcion,
                Estado = r.Estado,
                Fecha_Creacion = r.Fecha_Creacion,
                ID_Creador = r.ID_Creador,
                Fecha_Modificacion = r.Fecha_Modificacion
                
            });
        }


        public async Task<IEnumerable<RolesDTos>> ListarPorNombre(string Buscar)
        {
            if (string.IsNullOrWhiteSpace(Buscar))
                return Enumerable.Empty<RolesDTos>();

            var listar = await _repository.ListarRolesPorNombreAsync(Buscar);
            return listar.Select(r => new RolesDTos
            {
                ID_Rol = r.ID_Rol,
                Rol = r.Rol,
                Descripcion = r.Descripcion,
                Estado = r.Estado,
                Fecha_Creacion = r.Fecha_Creacion,
                ID_Creador = r.ID_Creador,
                Fecha_Modificacion = r.Fecha_Modificacion
            });

        }

        //Metodo Insertar

        public async Task NuevoRol(RolesDTos dto)
        {
            var orol = new Roles
            {

                Rol = dto.Rol,
                Descripcion = dto.Descripcion,
                Estado = dto.Estado,
                Fecha_Creacion = dto.Fecha_Creacion,
                ID_Creador = dto.ID_Creador,
         
            };

            await _repository.NuevoRolesAsync(orol);
        }

        //Metodo Editar
        public async Task EditarRol(RolesDTos dto)
        {
            var orol = new Roles
            {
                ID_Rol = dto.ID_Rol,
                Rol = dto.Rol,
                Descripcion = dto.Descripcion,
                Estado = dto.Estado,
      
                ID_Creador = dto.ID_Creador,
                Fecha_Modificacion = dto.Fecha_Modificacion
            };

            await _repository.EditarRolesAsync(orol);
        }

        //Metodo Eliminar
        public async Task EliminarRol(int id)
        {
            await _repository.EliminarRolesAsync(id);
        }
    }
}
