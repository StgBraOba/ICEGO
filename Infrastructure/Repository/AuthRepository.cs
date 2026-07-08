using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;
using Application.DTos;
using Application.Interfaces;
using Application.Model;
using Infrastructure.Database;

namespace Infrastructure.Repository
{
    public class AuthRepository : IUsuarioRepository
    {
        private readonly DBICEGO _connectinstring;
        public AuthRepository(DBICEGO connectinstring)
        {
            _connectinstring = connectinstring;
        }

        public async Task<UsuarioLoginResult?> LoginAsync(string correo)
        {
            using var connection = _connectinstring.CreateConnection();
            using var command = new SqlCommand("SP_Login", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@correo", correo);

            await connection.OpenAsync();

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new UsuarioLoginResult
                {
                    correo = reader["correo"].ToString(),

                    Contrasena = reader["Contrasena"].ToString(),
                    Rol = reader["Rol"].ToString()
                };
            }

            return null;
        }
    }
}
