using AutoMapper;
using CVirtual.Domain.Entities.Admin;
using CVirtual.Dto.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVirtual.Map
{
    public class AdminMap : Profile
    {
        public AdminMap()
        {
            CreateMap<UsuarioAdminEntity, ObtenerUsuarioResponse>()
                .ForMember(des => des.IdUsuario,  opt => opt.MapFrom(src => src.IdUsuario))
                .ForMember(des => des.IdRol,      opt => opt.MapFrom(src => src.IdRol))
                .ForMember(des => des.Nombres,    opt => opt.MapFrom(src => src.Nombres))
                .ForMember(des => des.ApPaterno,  opt => opt.MapFrom(src => src.ApPaterno))
                .ForMember(des => des.ApMaterno,  opt => opt.MapFrom(src => src.ApMaterno))
                .ForMember(des => des.Username,   opt => opt.MapFrom(src => src.Username))
                .ForMember(des => des.Correo,     opt => opt.MapFrom(src => src.Correo));

            CreateMap<ClienteAdminEntity, ObtenerClienteResponse>()
                .ForMember(des => des.IdCliente,       opt => opt.MapFrom(src => src.IdCliente))
                .ForMember(des => des.IdUsuario,       opt => opt.MapFrom(src => src.IdUsuario))
                .ForMember(des => des.RUC,             opt => opt.MapFrom(src => src.RUC))
                .ForMember(des => des.Telefono,        opt => opt.MapFrom(src => src.Telefono))
                .ForMember(des => des.Celular1,        opt => opt.MapFrom(src => src.Celular1))
                .ForMember(des => des.Celular2,        opt => opt.MapFrom(src => src.Celular2))
                .ForMember(des => des.NombreComercial, opt => opt.MapFrom(src => src.NombreComercial))
                .ForMember(des => des.Direccion,       opt => opt.MapFrom(src => src.Direccion))
                .ForMember(des => des.Logo,            opt => opt.MapFrom(src => src.Logo));
        }
    }
}
