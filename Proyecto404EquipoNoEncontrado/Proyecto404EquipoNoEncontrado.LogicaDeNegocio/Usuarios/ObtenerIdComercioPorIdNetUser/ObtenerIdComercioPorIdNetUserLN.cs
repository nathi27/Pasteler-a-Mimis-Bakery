using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ObtenerIdComercioPorIdNetUser;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ObtenerIdComercioPorIdNetUser;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ObtenerIdComercioPorIdNetUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.ObtenerIdComercioPorIdNetUser
{
    public class ObtenerIdComercioPorIdNetUserLN : IObtenerIdComercioPorIdNetUserLN
    {
        private readonly IObtenerIdComercioPorIdNetUserAD _obtenerIdComercioPorIdNetUser;

        public ObtenerIdComercioPorIdNetUserLN()
        {
            _obtenerIdComercioPorIdNetUser = new ObtenerIdComercioPorIdNetUserAD();
        }

        public int ObtenerIdComercio(string idNetUser)
        {
            Guid idNetUserGuid = Guid.Parse(idNetUser);

            return _obtenerIdComercioPorIdNetUser.ObtenerIdComercio(idNetUserGuid);
        }
    }
}
