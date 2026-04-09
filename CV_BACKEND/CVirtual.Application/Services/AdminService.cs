using AutoMapper;
using CVirtual.Application.IServices;
using CVirtual.DataAccess.SQLServer.IQueries;
using CVirtual.Domain.Entities.Admin;
using CVirtual.Dto.Admin;
using CVirtual.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVirtual.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminQuery _IAdminQuery;
        private readonly IMapper _IMapper;

        public AdminService(IAdminQuery iAdminQuery, IMapper iMapper)
        {
            _IAdminQuery = iAdminQuery;
            _IMapper = iMapper;
        }



        public async Task<BaseResponse<RegistrarUsuarioResponse>> CrearUsuarioCliente(RegistrarUsuarioRequest _RequestUsuarioCliente)
        {
            var _BaseResponse = new BaseResponse<RegistrarUsuarioResponse>
            {
                Code = "200",
                Success = true,
                Data = null,
                Validations = new List<MessageResponse>()
            };

            var idUsuario = await _IAdminQuery.CrearUsuario(_RequestUsuarioCliente);

            if (!idUsuario.HasValue)
            {
                _BaseResponse.Success = false;
                _BaseResponse.Data = new RegistrarUsuarioResponse { Exito = false, Mensaje = "No se pudo crear el usuario." };
                return _BaseResponse;
            }

            var clienteCreado = await _IAdminQuery.CrearCliente(idUsuario.Value, _RequestUsuarioCliente);

            _BaseResponse.Data = new RegistrarUsuarioResponse
            {
                Exito = clienteCreado,
                Mensaje = clienteCreado ? "Usuario y cliente creados exitosamente." : "Usuario creado, pero falló la creación del cliente."
            };

            if (!clienteCreado)
            {
                _BaseResponse.Success = false;
                _BaseResponse.Code = "500";
            }

            return _BaseResponse;
        }


        public async Task<BaseResponse<ICollection<ObtenerUsuarioResponse>>> ObtenerUsuarios()
        {
            var _BaseResponse = new BaseResponse<ICollection<ObtenerUsuarioResponse>>
            {
                Code = "200",
                Success = true,
                Data = null,
                Validations = new List<MessageResponse>()
            };

            try
            {
                var entidades = await _IAdminQuery.ObtenerUsuarios();
                _BaseResponse.Data = _IMapper.Map<ICollection<ObtenerUsuarioResponse>>(entidades);
            }
            catch (Exception ex)
            {
                _BaseResponse.Code = "400";
                _BaseResponse.Success = false;
                _BaseResponse.Message = "Error: " + ex.Message;
            }

            return _BaseResponse;
        }


        public async Task<BaseResponse<ObtenerUsuarioResponse>> ObtenerUsuarioPorId(int idUsuario)
        {
            var _BaseResponse = new BaseResponse<ObtenerUsuarioResponse>
            {
                Code = "200",
                Success = true,
                Data = null,
                Validations = new List<MessageResponse>()
            };

            try
            {
                var entidad = await _IAdminQuery.ObtenerUsuarioPorId(idUsuario);

                if (entidad == null)
                {
                    _BaseResponse.Code = "404";
                    _BaseResponse.Success = false;
                    _BaseResponse.Message = "Usuario no encontrado.";
                    return _BaseResponse;
                }

                _BaseResponse.Data = _IMapper.Map<ObtenerUsuarioResponse>(entidad);
            }
            catch (Exception ex)
            {
                _BaseResponse.Code = "400";
                _BaseResponse.Success = false;
                _BaseResponse.Message = "Error: " + ex.Message;
            }

            return _BaseResponse;
        }


        public async Task<BaseResponse<bool>> EditarUsuario(EditarUsuarioRequest request)
        {
            var _BaseResponse = new BaseResponse<bool>
            {
                Code = "200",
                Success = true,
                Data = false,
                Validations = new List<MessageResponse>()
            };

            try
            {
                if (request.IdUsuario <= 0)
                    throw new Exception("IdUsuario debe ser mayor que cero.");

                var result = await _IAdminQuery.EditarUsuario(request);

                _BaseResponse.Data = result;
                _BaseResponse.Message = result ? "Usuario actualizado exitosamente." : "No se pudo actualizar el usuario.";
            }
            catch (Exception ex)
            {
                _BaseResponse.Code = "400";
                _BaseResponse.Success = false;
                _BaseResponse.Message = "Error: " + ex.Message;
            }

            return _BaseResponse;
        }


        public async Task<BaseResponse<bool>> EliminarUsuario(int idUsuario)
        {
            var _BaseResponse = new BaseResponse<bool>
            {
                Code = "200",
                Success = true,
                Data = false,
                Validations = new List<MessageResponse>()
            };

            try
            {
                var result = await _IAdminQuery.EliminarUsuario(idUsuario);

                _BaseResponse.Data = result;
                _BaseResponse.Message = result ? "Usuario eliminado exitosamente." : "No se pudo eliminar el usuario.";
            }
            catch (Exception ex)
            {
                _BaseResponse.Code = "400";
                _BaseResponse.Success = false;
                _BaseResponse.Message = "Error: " + ex.Message;
            }

            return _BaseResponse;
        }


        public async Task<BaseResponse<ICollection<ObtenerClienteResponse>>> ObtenerClientes()
        {
            var _BaseResponse = new BaseResponse<ICollection<ObtenerClienteResponse>>
            {
                Code = "200",
                Success = true,
                Data = null,
                Validations = new List<MessageResponse>()
            };

            try
            {
                var entidades = await _IAdminQuery.ObtenerClientes();
                _BaseResponse.Data = _IMapper.Map<ICollection<ObtenerClienteResponse>>(entidades);
            }
            catch (Exception ex)
            {
                _BaseResponse.Code = "400";
                _BaseResponse.Success = false;
                _BaseResponse.Message = "Error: " + ex.Message;
            }

            return _BaseResponse;
        }


        public async Task<BaseResponse<ObtenerClienteResponse>> ObtenerClientePorId(int idCliente)
        {
            var _BaseResponse = new BaseResponse<ObtenerClienteResponse>
            {
                Code = "200",
                Success = true,
                Data = null,
                Validations = new List<MessageResponse>()
            };

            try
            {
                var entidad = await _IAdminQuery.ObtenerClientePorId(idCliente);

                if (entidad == null)
                {
                    _BaseResponse.Code = "404";
                    _BaseResponse.Success = false;
                    _BaseResponse.Message = "Cliente no encontrado.";
                    return _BaseResponse;
                }

                _BaseResponse.Data = _IMapper.Map<ObtenerClienteResponse>(entidad);
            }
            catch (Exception ex)
            {
                _BaseResponse.Code = "400";
                _BaseResponse.Success = false;
                _BaseResponse.Message = "Error: " + ex.Message;
            }

            return _BaseResponse;
        }


        public async Task<BaseResponse<bool>> EditarCliente(EditarClienteRequest request)
        {
            var _BaseResponse = new BaseResponse<bool>
            {
                Code = "200",
                Success = true,
                Data = false,
                Validations = new List<MessageResponse>()
            };

            try
            {
                if (request.IdCliente <= 0)
                    throw new Exception("IdCliente debe ser mayor que cero.");

                var result = await _IAdminQuery.EditarCliente(request);

                _BaseResponse.Data = result;
                _BaseResponse.Message = result ? "Cliente actualizado exitosamente." : "No se pudo actualizar el cliente.";
            }
            catch (Exception ex)
            {
                _BaseResponse.Code = "400";
                _BaseResponse.Success = false;
                _BaseResponse.Message = "Error: " + ex.Message;
            }

            return _BaseResponse;
        }


        public async Task<BaseResponse<bool>> EliminarCliente(int idCliente)
        {
            var _BaseResponse = new BaseResponse<bool>
            {
                Code = "200",
                Success = true,
                Data = false,
                Validations = new List<MessageResponse>()
            };

            try
            {
                var result = await _IAdminQuery.EliminarCliente(idCliente);

                _BaseResponse.Data = result;
                _BaseResponse.Message = result ? "Cliente eliminado exitosamente." : "No se pudo eliminar el cliente.";
            }
            catch (Exception ex)
            {
                _BaseResponse.Code = "400";
                _BaseResponse.Success = false;
                _BaseResponse.Message = "Error: " + ex.Message;
            }

            return _BaseResponse;
        }

    }
}
