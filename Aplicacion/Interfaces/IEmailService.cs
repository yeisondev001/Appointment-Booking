using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Interfaces
{
    public interface IEmailService
    {
        Task EnviarConfirmacionAsync(string toEmail, string nombre, DateTime fecha, TimeSpan hora, string estado);
    }
}
