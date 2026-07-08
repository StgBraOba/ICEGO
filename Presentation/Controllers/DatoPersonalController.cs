using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.DTos;
using Application.Services;
using Microsoft.VisualBasic;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DatoPersonalController : ControllerBase
    {
        private readonly DatosPersonalesServices _services;

        public DatoPersonalController(DatosPersonalesServices services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<IActionResult> ListarDatosPersonales()
        {
            try
            {
                var lista = await _services.ListarDatosPersonales();
                return Ok(lista);
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal Server Error" + ex.Message);
            }
        }

        [HttpPost("NuevoDatoPersonal")]
        public async Task<IActionResult> NuevoDatosPersonales(DatosPersonalesDTos dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { msj = "El modelo no es valido" });
                }
                await _services.NuevoDatosPersonales(dto);
                return StatusCode(201, "dato agregado correctamente");
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal Server Error" + ex.Message);
            }
        }

        [HttpPut("Editar/{id}")]
        public async Task<IActionResult> EditarDatosPersonales(int id, [FromBody] DatosPersonalesDTos dTo)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { msj = "El modelo no es valido" });
                }
                if (id != dTo.ID_Dato_personal)
                {
                    return BadRequest(new { msj = "Id no valido" });
                }

                dTo.ID_Dato_personal = id;
                await _services.EditarDatosPersonales(dTo);
                return NoContent();
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal Server Error" + ex.Message);
            }
        }

        //Metodo Eliminas
        [HttpDelete("Eliminar/{id}")]
        public async Task<IActionResult> EliminarDatosPersonales(int id)
        {
            await _services.EliminarDatosPersonales(id);
            return NoContent();
        }
    }
}
