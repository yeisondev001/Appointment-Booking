using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Interfaces
{
    public interface IAppLogger
    {
        void Info(string mensaje, string usuario = "");
        void Error(string mensaje, string usuario = "");
    }
}
