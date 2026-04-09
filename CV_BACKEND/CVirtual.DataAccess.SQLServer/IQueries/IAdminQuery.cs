using CVirtual.Domain.Entities.Admin;
using CVirtual.Dto.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVirtual.DataAccess.SQLServer.IQueries
{
    public interface IAdminQuery
    {
        Task<int?> CrearUsuario(RegistrarUsuarioRequest request);
        Task<bool> CrearCliente(int idUsuario, RegistrarUsuarioRequest request);

        Task<ICollection<UsuarioAdminEntity>> ObtenerUsuarios();
        Task<UsuarioAdminEntity> ObtenerUsuarioPorId(int idUsuario);
        Task<bool> EditarUsuario(EditarUsuarioRequest request);
        Task<bool> EliminarUsuario(int idUsuario);

        Task<ICollection<ClienteAdminEntity>> ObtenerClientes();
        Task<ClienteAdminEntity> ObtenerClientePorId(int idCliente);
        Task<bool> EditarCliente(EditarClienteRequest request);
        Task<bool> EliminarCliente(int idCliente);
    }
}
