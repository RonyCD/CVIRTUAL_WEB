using CVirtual.Application.IServices;
using CVirtual.Dto.Admin;
using CVirtual.Dto.CuentaUsuario;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CVirtual.Api.Controllers.V1
{
    [Route("api/v1/admin")]
    [ApiController]
    public class AdminController : BaseCVirtualController
    {
        private readonly IAdminService _IAdminService;

        public AdminController(IAdminService iAdminService)
        {
            _IAdminService = iAdminService;
        }


        [HttpPost]
        [Route("crear-usuario")]
        [Produces("application/json")]
        public async Task<IActionResult> CrearUsuario([FromBody] RegistrarUsuarioRequest _Request)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos inválidos");

            var _Result = await _IAdminService.CrearUsuarioCliente(_Request);

            return Ok(_Result);
        }


        [HttpGet]
        [Route("obtener-usuarios")]
        [Produces("application/json")]
        public async Task<IActionResult> ObtenerUsuarios()
        {
            var _Result = await _IAdminService.ObtenerUsuarios();

            if (!_Result.Success)
                return BadRequest(new { _Result.Message });

            return Ok(_Result);
        }


        [HttpGet]
        [Route("obtener-usuario")]
        [Produces("application/json")]
        public async Task<IActionResult> ObtenerUsuarioPorId(int _IdUsuario)
        {
            var _Result = await _IAdminService.ObtenerUsuarioPorId(_IdUsuario);

            if (!_Result.Success)
                return BadRequest(new { _Result.Message });

            return Ok(_Result);
        }


        [HttpPut]
        [Route("editar-usuario")]
        [Produces("application/json")]
        public async Task<IActionResult> EditarUsuario([FromBody] EditarUsuarioRequest _Request)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos inválidos");

            var _Result = await _IAdminService.EditarUsuario(_Request);

            if (!_Result.Success)
                return BadRequest(new { _Result.Message });

            return Ok(_Result);
        }


        [HttpDelete]
        [Route("eliminar-usuario")]
        [Produces("application/json")]
        public async Task<IActionResult> EliminarUsuario(int _IdUsuario)
        {
            var _Result = await _IAdminService.EliminarUsuario(_IdUsuario);

            if (!_Result.Success)
                return BadRequest(new { _Result.Message });

            return Ok(_Result);
        }


        [HttpGet]
        [Route("obtener-clientes")]
        [Produces("application/json")]
        public async Task<IActionResult> ObtenerClientes()
        {
            var _Result = await _IAdminService.ObtenerClientes();

            if (!_Result.Success)
                return BadRequest(new { _Result.Message });

            return Ok(_Result);
        }


        [HttpGet]
        [Route("obtener-cliente")]
        [Produces("application/json")]
        public async Task<IActionResult> ObtenerClientePorId(int _IdCliente)
        {
            var _Result = await _IAdminService.ObtenerClientePorId(_IdCliente);

            if (!_Result.Success)
                return BadRequest(new { _Result.Message });

            return Ok(_Result);
        }


        [HttpPut]
        [Route("editar-cliente")]
        [Produces("application/json")]
        public async Task<IActionResult> EditarCliente([FromBody] EditarClienteRequest _Request)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos inválidos");

            var _Result = await _IAdminService.EditarCliente(_Request);

            if (!_Result.Success)
                return BadRequest(new { _Result.Message });

            return Ok(_Result);
        }


        [HttpDelete]
        [Route("eliminar-cliente")]
        [Produces("application/json")]
        public async Task<IActionResult> EliminarCliente(int _IdCliente)
        {
            var _Result = await _IAdminService.EliminarCliente(_IdCliente);

            if (!_Result.Success)
                return BadRequest(new { _Result.Message });

            return Ok(_Result);
        }


    }
}
