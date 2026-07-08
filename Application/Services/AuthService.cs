using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTos;
using Application.Interfaces;
using BCrypt.Net;

namespace Application.Services
{
    public class AuthService : IAuthService
    {

        private readonly IUsuarioRepository _repository;
        private readonly IJWTService _jwtService;

        private bool VerifyPassword(string password, string storedHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, storedHash);
        }

        public AuthService(IUsuarioRepository repository, IJWTService jwtService)
        {
            _repository = repository;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDTO> Login(LogInDTO request)
        {
            var user = await _repository.LoginAsync(request.Correo);

            if (user == null)
                return new AuthResponseDTO(false, "Usuario no existe");


            Console.WriteLine("Username recibido: " + request.Correo);
            Console.WriteLine("Password recibida: '" + request.Contrasena + "'");
            Console.WriteLine("Hash en BD: " + user.Contrasena);

            if (!BCrypt.Net.BCrypt.Verify(request.Contrasena, user.Contrasena))
                return new AuthResponseDTO(false, "Contraseña incorrecta");

            var token = _jwtService.CreateToken(user.correo, user.Rol);

            return new AuthResponseDTO(true, "Login Exitoso", token);
        }
    }
}
