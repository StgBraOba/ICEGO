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
    public class UsuariosServices
    {
        private readonly IEnumerableUsuarios _repository;
        //_reposoroty
        public UsuariosServices(IEnumerableUsuarios repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<UsuariosDTos>> ListarUsuarios()
        {
            var listar = await _repository.ListarUsuariosAsync();

            return listar.Select(r => new UsuariosDTos
            {
                ID_Usuario = r.ID_Usuario,
                ID_Rol = r.ID_Rol,
                ID_Tipo_Estado = r.ID_Tipo_Estado,
                ID_datos_personales = r.ID_datos_personales,
                Correo = r.Correo,
                Contrasena = r.Contrasena,
                Fecha_Creacion = r.Fecha_Creacion,
                ID_Creador = r.ID_Creador,
                Fecha_Modificacion = r.Fecha_Modificacion

            });
        }


        public async Task<IEnumerable<UsuariosDTos>> ListarPorNombre(string Buscar)
        {
            if (string.IsNullOrWhiteSpace(Buscar))
                return Enumerable.Empty<UsuariosDTos>();

            var listar = await _repository.ListarUsuariosPorNombreAsync(Buscar);
            return listar.Select(r => new UsuariosDTos
            {
                ID_Usuario = r.ID_Usuario,
                ID_Rol = r.ID_Rol,
                ID_Tipo_Estado = r.ID_Tipo_Estado,
                ID_datos_personales = r.ID_datos_personales,
                Correo = r.Correo,
                Contrasena = r.Contrasena,
                Fecha_Creacion = r.Fecha_Creacion,
                ID_Creador = r.ID_Creador,
                Fecha_Modificacion = r.Fecha_Modificacion
            });

        }

        //Metodo Insertar

        public async Task NuevoUsuarios(UsuariosDTos dto)
        {
            var ousuario = new Usuarios
            {
                ID_Rol = dto.ID_Rol,
                ID_Tipo_Estado = dto.ID_Tipo_Estado,
                ID_datos_personales = dto.ID_datos_personales,
                Correo = dto.Correo,
                Contrasena = dto.Contrasena,
                Fecha_Creacion = dto.Fecha_Creacion,
                ID_Creador = dto.ID_Creador,
                Fecha_Modificacion = dto.Fecha_Modificacion

            };

            await _repository.NuevoUsuariosAsync(ousuario);
        }

        //Metodo Editar
        public async Task EditarUsuarios(UsuariosDTos dto)
        {
            var ousuario = new Usuarios
            {
                ID_Usuario = dto.ID_Usuario,
                ID_Rol = dto.ID_Rol,
                ID_Tipo_Estado = dto.ID_Tipo_Estado,
                ID_datos_personales = dto.ID_datos_personales,
                Correo = dto.Correo,
                Contrasena = dto.Contrasena,
                Fecha_Creacion = dto.Fecha_Creacion,
                ID_Creador = dto.ID_Creador,
                Fecha_Modificacion = dto.Fecha_Modificacion
            };

            await _repository.EditarUsuariosAsync(ousuario);
        }

        //Metodo Eliminar
        public async Task EliminarUsuarios(int id)
        {
            await _repository.EliminarUsuariosAsync(id);
        }
    }
}
