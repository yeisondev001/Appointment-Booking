using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTOs;
using Dominio.Entidades;

namespace Aplicacion.Interfaces
{
    public interface IAuthService
    {
        Task<Usuario> RegistrarAsync(RegistroDto dto);
        Task<Usuario?> LoginAsync(LoginDto dto);
    }
}
