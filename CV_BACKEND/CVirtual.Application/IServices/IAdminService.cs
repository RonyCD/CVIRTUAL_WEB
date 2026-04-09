using CVirtual.Dto.Admin;
using CVirtual.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVirtual.Application.IServices
{
    public interface IAdminService
    {
        Task<BaseResponse<RegistrarUsuarioResponse>> CrearUsuarioCliente(RegistrarUsuarioRequest _RequestUsuarioCliente);

        Task<BaseResponse<ICollection<ObtenerUsuarioResponse>>> ObtenerUsuarios();
        Task<BaseResponse<ObtenerUsuarioResponse>> ObtenerUsuarioPorId(int idUsuario);
        Task<BaseResponse<bool>> EditarUsuario(EditarUsuarioRequest request);
        Task<BaseResponse<bool>> EliminarUsuario(int idUsuario);

        Task<BaseResponse<ICollection<ObtenerClienteResponse>>> ObtenerClientes();
        Task<BaseResponse<ObtenerClienteResponse>> ObtenerClientePorId(int idCliente);
        Task<BaseResponse<bool>> EditarCliente(EditarClienteRequest request);
        Task<BaseResponse<bool>> EliminarCliente(int idCliente);
    }
}
