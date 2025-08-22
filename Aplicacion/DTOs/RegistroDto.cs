using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs
{
    public record RegistroDto(string Nombre, string Email, string Password, string Rol = "Usuario");
}
