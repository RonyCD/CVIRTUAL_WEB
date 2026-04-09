using CVirtual.DataAccess.SQLServer.Commands;
using CVirtual.DataAccess.SQLServer.IQueries;
using CVirtual.Domain.Contract;
using CVirtual.Dto.Admin;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVirtual.DataAccess.SQLServer.Queries
{
    public class AdminQuery : BaseUnitOfWork, IAdminQuery
    {

        public AdminQuery(ISeguridadDbContext context) : base(context, true)
        {

        }

        public async Task<int?> CrearUsuario(RegistrarUsuarioRequest request)
        {
            using (SqlConnection cnn = new SqlConnection(_ctx.SQLCnn()))
            {
                await cnn.OpenAsync();

                using (var command = new SqlCommand("SP_CV_API_USUARIO_CREAR", cnn))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@IdRol", request.IdRol);
                    command.Parameters.AddWithValue("@Nombres", request.Nombres);
                    command.Parameters.AddWithValue("@ApPaterno", request.ApPaterno);
                    command.Parameters.AddWithValue("@ApMaterno", request.ApMaterno);
                    command.Parameters.AddWithValue("@Username", request.Username);
                    command.Parameters.AddWithValue("@Correo", request.Correo);
                    command.Parameters.AddWithValue("@Contrasenia", request.Contrasenia);

                    // Parametro de salida
                    var idUsuarioParam = new SqlParameter("@IdUsuario", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(idUsuarioParam);

                    await command.ExecuteNonQueryAsync();

                    // Retornar el ID generado
                    return (int?)idUsuarioParam.Value;
                }
            }
        }

        public async Task<bool> CrearCliente(int idUsuario, RegistrarUsuarioRequest request)
        {
            using (SqlConnection cnn = new SqlConnection(_ctx.SQLCnn()))
            {
                await cnn.OpenAsync();

                using (var command = new SqlCommand("SP_CV_API_CLIENTE_CREAR", cnn))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    command.Parameters.AddWithValue("@RUC", request.RUC);
                    command.Parameters.AddWithValue("@Telefono", request.Telefono);
                    command.Parameters.AddWithValue("@Celular1", request.Celular1);
                    command.Parameters.AddWithValue("@Celular2", request.Celular2);
                    command.Parameters.AddWithValue("@NombreComercial", request.NombreComercial);
                    command.Parameters.AddWithValue("@Direccion", request.Direccion);
                    command.Parameters.AddWithValue("@Logo", request.Logo ?? (object)DBNull.Value);

                    var idClienteParam = new SqlParameter("@IdCliente", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(idClienteParam);

                    await command.ExecuteNonQueryAsync();

                    return idClienteParam.Value != null;
                }
            }
        }


        public async Task<ICollection<UsuarioAdminEntity>> ObtenerUsuarios()
        {
            var usuarios = new List<UsuarioAdminEntity>();

            using (SqlConnection cnn = new SqlConnection(_ctx.SQLCnn()))
            {
                await cnn.OpenAsync();

                using (var command = new SqlCommand("SP_CV_API_USUARIO_OBTENER", cnn))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            usuarios.Add(new UsuarioAdminEntity
                            {
                                IdUsuario  = reader.GetInt32(reader.GetOrdinal("ID_USUARIO")),
                                IdRol      = reader.GetInt32(reader.GetOrdinal("ID_ROL")),
                                Nombres    = reader.GetString(reader.GetOrdinal("NOMBRES")),
                                ApPaterno  = reader.GetString(reader.GetOrdinal("AP_PATERNO")),
                                ApMaterno  = reader.GetString(reader.GetOrdinal("AP_MATERNO")),
                                Username   = reader.GetString(reader.GetOrdinal("USERNAME")),
                                Correo     = reader.GetString(reader.GetOrdinal("CORREO"))
                            });
                        }
                    }
                }
            }

            return usuarios;
        }


        public async Task<UsuarioAdminEntity> ObtenerUsuarioPorId(int idUsuario)
        {
            UsuarioAdminEntity usuario = null;

            using (SqlConnection cnn = new SqlConnection(_ctx.SQLCnn()))
            {
                await cnn.OpenAsync();

                using (var command = new SqlCommand("SP_CV_API_USUARIO_OBTENER_ID", cnn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IdUsuario", idUsuario);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            usuario = new UsuarioAdminEntity
                            {
                                IdUsuario  = reader.GetInt32(reader.GetOrdinal("ID_USUARIO")),
                                IdRol      = reader.GetInt32(reader.GetOrdinal("ID_ROL")),
                                Nombres    = reader.GetString(reader.GetOrdinal("NOMBRES")),
                                ApPaterno  = reader.GetString(reader.GetOrdinal("AP_PATERNO")),
                                ApMaterno  = reader.GetString(reader.GetOrdinal("AP_MATERNO")),
                                Username   = reader.GetString(reader.GetOrdinal("USERNAME")),
                                Correo     = reader.GetString(reader.GetOrdinal("CORREO"))
                            };
                        }
                    }
                }
            }

            return usuario;
        }


        public async Task<bool> EditarUsuario(EditarUsuarioRequest request)
        {
            using (SqlConnection cnn = new SqlConnection(_ctx.SQLCnn()))
            {
                await cnn.OpenAsync();

                using (var command = new SqlCommand("SP_CV_API_USUARIO_EDITAR", cnn))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@IdUsuario",  request.IdUsuario);
                    command.Parameters.AddWithValue("@IdRol",      request.IdRol);
                    command.Parameters.AddWithValue("@Nombres",    request.Nombres);
                    command.Parameters.AddWithValue("@ApPaterno",  request.ApPaterno);
                    command.Parameters.AddWithValue("@ApMaterno",  request.ApMaterno);
                    command.Parameters.AddWithValue("@Username",   request.Username);
                    command.Parameters.AddWithValue("@Correo",     request.Correo);

                    var rowsAffected = (int)await command.ExecuteScalarAsync();
                    return rowsAffected > 0;
                }
            }
        }


        public async Task<bool> EliminarUsuario(int idUsuario)
        {
            using (SqlConnection cnn = new SqlConnection(_ctx.SQLCnn()))
            {
                await cnn.OpenAsync();

                using (var command = new SqlCommand("SP_CV_API_USUARIO_ELIMINAR", cnn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IdUsuario", idUsuario);

                    var result = await command.ExecuteScalarAsync();
                    return result != null && Convert.ToInt32(result) > 0;
                }
            }
        }


        public async Task<ICollection<ClienteAdminEntity>> ObtenerClientes()
        {
            var clientes = new List<ClienteAdminEntity>();

            using (SqlConnection cnn = new SqlConnection(_ctx.SQLCnn()))
            {
                await cnn.OpenAsync();

                using (var command = new SqlCommand("SP_CV_API_CLIENTE_OBTENER", cnn))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            clientes.Add(new ClienteAdminEntity
                            {
                                IdCliente       = reader.GetInt32(reader.GetOrdinal("ID_CLIENTE")),
                                IdUsuario       = reader.GetInt32(reader.GetOrdinal("ID_USUARIO")),
                                RUC             = reader.GetString(reader.GetOrdinal("RUC")),
                                Telefono        = reader.GetString(reader.GetOrdinal("TELEFONO")),
                                Celular1        = reader.GetString(reader.GetOrdinal("CELULAR1")),
                                Celular2        = reader.GetString(reader.GetOrdinal("CELULAR2")),
                                NombreComercial = reader.GetString(reader.GetOrdinal("NOMBRE_COMERCIAL")),
                                Direccion       = reader.GetString(reader.GetOrdinal("DIRECCION")),
                                Logo            = reader.IsDBNull(reader.GetOrdinal("LOGO")) ? null : reader.GetString(reader.GetOrdinal("LOGO"))
                            });
                        }
                    }
                }
            }

            return clientes;
        }


        public async Task<ClienteAdminEntity> ObtenerClientePorId(int idCliente)
        {
            ClienteAdminEntity cliente = null;

            using (SqlConnection cnn = new SqlConnection(_ctx.SQLCnn()))
            {
                await cnn.OpenAsync();

                using (var command = new SqlCommand("SP_CV_API_CLIENTE_OBTENER_ID", cnn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IdCliente", idCliente);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            cliente = new ClienteAdminEntity
                            {
                                IdCliente       = reader.GetInt32(reader.GetOrdinal("ID_CLIENTE")),
                                IdUsuario       = reader.GetInt32(reader.GetOrdinal("ID_USUARIO")),
                                RUC             = reader.GetString(reader.GetOrdinal("RUC")),
                                Telefono        = reader.GetString(reader.GetOrdinal("TELEFONO")),
                                Celular1        = reader.GetString(reader.GetOrdinal("CELULAR1")),
                                Celular2        = reader.GetString(reader.GetOrdinal("CELULAR2")),
                                NombreComercial = reader.GetString(reader.GetOrdinal("NOMBRE_COMERCIAL")),
                                Direccion       = reader.GetString(reader.GetOrdinal("DIRECCION")),
                                Logo            = reader.IsDBNull(reader.GetOrdinal("LOGO")) ? null : reader.GetString(reader.GetOrdinal("LOGO"))
                            };
                        }
                    }
                }
            }

            return cliente;
        }


        public async Task<bool> EditarCliente(EditarClienteRequest request)
        {
            using (SqlConnection cnn = new SqlConnection(_ctx.SQLCnn()))
            {
                await cnn.OpenAsync();

                using (var command = new SqlCommand("SP_CV_API_CLIENTE_EDITAR", cnn))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@IdCliente",       request.IdCliente);
                    command.Parameters.AddWithValue("@RUC",             request.RUC);
                    command.Parameters.AddWithValue("@Telefono",        request.Telefono);
                    command.Parameters.AddWithValue("@Celular1",        request.Celular1);
                    command.Parameters.AddWithValue("@Celular2",        request.Celular2);
                    command.Parameters.AddWithValue("@NombreComercial", request.NombreComercial);
                    command.Parameters.AddWithValue("@Direccion",       request.Direccion);
                    command.Parameters.AddWithValue("@Logo",            request.Logo ?? (object)DBNull.Value);

                    var rowsAffected = (int)await command.ExecuteScalarAsync();
                    return rowsAffected > 0;
                }
            }
        }


        public async Task<bool> EliminarCliente(int idCliente)
        {
            using (SqlConnection cnn = new SqlConnection(_ctx.SQLCnn()))
            {
                await cnn.OpenAsync();

                using (var command = new SqlCommand("SP_CV_API_CLIENTE_ELIMINAR", cnn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IdCliente", idCliente);

                    var result = await command.ExecuteScalarAsync();
                    return result != null && Convert.ToInt32(result) > 0;
                }
            }
        }


    }
}
