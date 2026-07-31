using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ExisteIdentificacionUsuario
{
    public interface IExisteIdentificacionUsuarioAD
    {
        bool ExisteIdentificacionUsuario(string identificacion, int? idUsuario = null);
    }
}
