using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Application;
using Domain;
using Infrastructure.Database;
using Application.Interfaces;
using System.Data;
using System.Reflection.Metadata;

namespace Infrastructure.Repository
{
    public class RolesRepository : IEnumerableRoles
    {
        private readonly DBICEGO _connectinstring;
        public RolesRepository(DBICEGO connectinstring)
        {
            _connectinstring = connectinstring;
        }


        public async Task<IEnumerable<Roles>> ListarRolesAsync()
        {
            var olist = new List<Roles>();

            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.SP_Seleccionar_Roles", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        olist.Add(new Roles
                        {
                            ID_Rol = Convert.ToInt32(dr["ID_Rol"]),
                            Rol = dr["Rol"].ToString(),
                            Descripcion = dr["Descripcion"].ToString(),
                            Estado = dr["Estado"].ToString(),
                            ID_Creador = Convert.ToInt32(dr["ID_Creador"])
                        });
                    }
                }
                return olist;
            }
        }

        public async Task EditarRolesAsync(Roles orol)
        {
            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.SP_Actualizar_Rol", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ID_Rol", orol.ID_Rol));
                cmd.Parameters.Add(new SqlParameter("@Rol", orol.Rol));
                cmd.Parameters.Add(new SqlParameter("@Estado", orol.Estado));
                cmd.Parameters.Add(new SqlParameter("@Descripcion", orol.Descripcion));

                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task EliminarRolesAsync(int id)
        {
            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.SP_Eliminar_Rol_Logico", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ID_Rol", id));


                await cmd.ExecuteNonQueryAsync();
            }
        }



        public async Task<IEnumerable<Roles>> ListarRolesPorNombreAsync(string Buscar)
        {
            throw new NotImplementedException();
        }

        public async Task NuevoRolesAsync(Roles orol)
        {
            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.ñSP_Insertar_Rol", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@Rol", orol.Rol));
                cmd.Parameters.Add(new SqlParameter("@Descripcion", orol.Descripcion));
                cmd.Parameters.Add(new SqlParameter("@Estado", orol.Estado));
                cmd.Parameters.Add(new SqlParameter("@ID_Creador", orol.ID_Creador));

                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
