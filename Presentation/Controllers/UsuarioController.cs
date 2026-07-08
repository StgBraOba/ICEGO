using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.DTos;
using Application.Services;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {

        private readonly UsuariosServices _services;

        public UsuarioController(UsuariosServices services)
        {
            _services = services;
        }


        [HttpGet]
        public async Task<IActionResult> ListarUsuario()
        {
            try
            {
                var lista = await _services.ListarUsuarios();
                return Ok(lista);
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal Server Error" + ex.Message);
            }
        }


        [HttpPost("NuevoUsuario")]
        public async Task<IActionResult> NuevoUsuario(UsuariosDTos dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { msj = "El modelo no es valido" });
                }
                await _services.NuevoUsuarios(dto);
                return StatusCode(201, "Usuario agregada correctamente");
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal Server Error" + ex.Message);
            }
        }


        [HttpPut("Editar/{id}")]
        public async Task<IActionResult> EditarUsuario(int id, [FromBody] UsuariosDTos dTo)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { msj = "El modelo no es valido" });
                }
                if (id != dTo.ID_Usuario)
                {
                    return BadRequest(new { msj = "El Id no coincide" });
                }

                dTo.ID_Usuario = id;
                await _services.EditarUsuarios(dTo);
                return NoContent();
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal Server Error" + ex.Message);
            }
        }


        [HttpDelete("Eliminar/{id}")]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            await _services.EliminarUsuarios(id);
            return NoContent();
        }


 


        [HttpGet("test-bcrypt")]
        public IActionResult TestBcrypt()
        {
            string password = "12345";

            string hash = BCrypt.Net.BCrypt.HashPassword(password);

            bool resultado = BCrypt.Net.BCrypt.Verify(password, hash);



            return Ok(new
            {
                password = password,
                hash = hash,
                verify = resultado
            });
        }

    }
}
