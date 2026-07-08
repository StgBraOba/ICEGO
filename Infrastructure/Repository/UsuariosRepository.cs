using Application.Interfaces;
using Domain;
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
    public class UsuariosRepository : IEnumerableUsuarios
    {

        private readonly DBICEGO _connectinstring;
        public UsuariosRepository(DBICEGO connectinstring)
        {
            _connectinstring = connectinstring;
        }

        public async Task<IEnumerable<Usuarios>> ListarUsuariosAsync()
        {
            var olist = new List<Usuarios>();

            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.SP_Seleccionar_Usuario", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        olist.Add(new Usuarios
                        {
                            ID_Usuario = Convert.ToInt32(dr["ID_Usuario"]),
                            ID_Rol = Convert.ToInt32(dr["ID_Rol"]),
                            ID_Tipo_Estado = Convert.ToInt32(dr["ID_Tipo_Estado"]),
                            ID_datos_personales = Convert.ToInt32(dr["ID_datos_personales"]),
                            Correo = dr["Correo"].ToString(),
                            Contrasena = dr["Contrasena"].ToString(),
                            Fecha_Creacion = (Convert.ToDateTime(dr["Fecha_Creacion"])),
                            ID_Creador = Convert.ToInt32(dr["ID_Creador"]),
                            Fecha_Modificacion = (Convert.ToDateTime(dr["Fecha_Modificacion"]))
                        });
                    }
                }
                return olist;
            }
        }

        public Task<IEnumerable<Usuarios>> ListarUsuariosPorNombreAsync(string Buscar)
        {
            throw new NotImplementedException();
        }

        public async Task NuevoUsuariosAsync(Usuarios ousuario)
        {
            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            string hash = BCrypt.Net.BCrypt.HashPassword(ousuario.Contrasena);

            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.SP_Insertar_Usuario", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@ID_Rol", ousuario.ID_Rol));

                cmd.Parameters.Add(new SqlParameter("@ID_Tipo_Estado", ousuario.ID_Tipo_Estado));
                cmd.Parameters.Add(new SqlParameter("@ID_datos_personales", ousuario.ID_datos_personales));

                cmd.Parameters.Add(new SqlParameter("@Correo", ousuario.Correo));
                cmd.Parameters.Add(new SqlParameter("@ID_Creador", ousuario.ID_Creador));

                cmd.Parameters.Add(new SqlParameter("@Contrasena", hash));

                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task EditarUsuariosAsync(Usuarios ousuario)
        {
            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            string hash = BCrypt.Net.BCrypt.HashPassword(ousuario.Contrasena);


            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.SP_Actualizar_Usuario", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Id_Usuario", ousuario.ID_Usuario));
                cmd.Parameters.Add(new SqlParameter("@ID_Rol", ousuario.ID_Rol));

                cmd.Parameters.Add(new SqlParameter("@ID_Tipo_Estado", ousuario.ID_Tipo_Estado));
                cmd.Parameters.Add(new SqlParameter("@ID_datos_personales", ousuario.ID_datos_personales));

                cmd.Parameters.Add(new SqlParameter("@Correo", ousuario.Correo));
                cmd.Parameters.Add(new SqlParameter("@ID_Creador", ousuario.ID_Creador));

                cmd.Parameters.Add(new SqlParameter("@Contrasena", hash));

                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task EliminarUsuariosAsync(int id)
        {
            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.SP_Eliminar_Usuario", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ID_Usuario", id));


                await cmd.ExecuteNonQueryAsync();
            }
        }




    }
}
