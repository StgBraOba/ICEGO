using Application.Interfaces;
using Domain;
using Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository
{
    public class DatosPersonalesRepository : IEnumerableDatosPersonales
    {
        private readonly DBICEGO _connectinstring;
        public DatosPersonalesRepository(DBICEGO connectinstring)
        {
            _connectinstring = connectinstring;
        }

        public async Task<IEnumerable<DatosPersonales>> ListarDatosPersonalesAsync()
        {
            var olist = new List<DatosPersonales>();

            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.SP_Seleccionar_Datos_Personales", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        olist.Add(new DatosPersonales
                        {
                            ID_Dato_personal = Convert.ToInt32(dr["ID_Dato_personal"]),
                            Primer_nombre = dr["Primer_nombre"].ToString(),
                            Segundo_nombre = dr["Segundo_nombre"].ToString(),
                            Primer_apellido = dr["Primer_apellido"].ToString(),
                            Segundo_apellido = dr["Segundo_apellido"].ToString(),
                            Fecha_Cumpleanos = DateOnly.FromDateTime(Convert.ToDateTime(dr["Fecha_Cumpleanos"])),
                            Edad = Convert.ToInt32(dr["Edad"]),
                            Departamento = dr["Departamento"].ToString(),
                            Ubicacion = dr["Ubicacion"].ToString(),
                            Fecha_Creacion = (Convert.ToDateTime(dr["Fecha_Creacion"])),
                            Fecha_Modificacion = (Convert.ToDateTime(dr["Fecha_Modificacion"]))
                        });
                    }
                }
                return olist;
            }
        }

        public Task<IEnumerable<DatosPersonales>> ListarDatosPersonalesPorNombreAsync(string Buscar)
        {
            throw new NotImplementedException();
        }


        public async Task NuevoDatosPersonalesAsync(DatosPersonales oDatosPersonales)
        {
            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.SP_Insertar_Dato_Personal", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@Primer_Nombre", oDatosPersonales.Primer_nombre));
                cmd.Parameters.Add(new SqlParameter("@Segundo_nombre", oDatosPersonales.Segundo_nombre));
                cmd.Parameters.Add(new SqlParameter("@Primer_apellido", oDatosPersonales.Primer_apellido));
                cmd.Parameters.Add(new SqlParameter("@Segundo_apellido", oDatosPersonales.Segundo_apellido));
                cmd.Parameters.Add(new SqlParameter("@Fecha_Cumpleanos", oDatosPersonales.Fecha_Cumpleanos));
                cmd.Parameters.Add(new SqlParameter("@Edad", oDatosPersonales.Edad));
                cmd.Parameters.Add(new SqlParameter("@Departamento", oDatosPersonales.Departamento));
                cmd.Parameters.Add(new SqlParameter("@Ubicacion", oDatosPersonales.Ubicacion));

                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task EditarDatosPersonalesAsync(DatosPersonales oDatosPersonales)
        {
            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.SP_Actualizar_Dato_personal", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ID_Dato_personal", oDatosPersonales.ID_Dato_personal));
                cmd.Parameters.Add(new SqlParameter("@Primer_Nombre", oDatosPersonales.Primer_nombre));
                cmd.Parameters.Add(new SqlParameter("@Segundo_nombre", oDatosPersonales.Segundo_nombre));
                cmd.Parameters.Add(new SqlParameter("@Primer_apellido", oDatosPersonales.Primer_apellido));
                cmd.Parameters.Add(new SqlParameter("@Segundo_apellido", oDatosPersonales.Segundo_apellido));
                cmd.Parameters.Add(new SqlParameter("@Fecha_Cumpleanos", oDatosPersonales.Fecha_Cumpleanos));
                cmd.Parameters.Add(new SqlParameter("@Edad", oDatosPersonales.Edad));
                cmd.Parameters.Add(new SqlParameter("@Departamento", oDatosPersonales.Departamento));
                cmd.Parameters.Add(new SqlParameter("@Ubicacion", oDatosPersonales.Ubicacion));

                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task EliminarDatosPersonalesAsync(int id)
        {
            using var con = _connectinstring.CreateConnection();
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("SEGURIDAD.SP_Eliminar_Dato_personal", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ID_Dato_personal", id));


                await cmd.ExecuteNonQueryAsync();
            }
        }




    }
}
