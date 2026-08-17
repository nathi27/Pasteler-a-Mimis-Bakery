using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ObtenerIdComercioPorIdNetUser;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ObtenerIdComercioPorIdNetUser
{
    public class ObtenerIdComercioPorIdNetUserAD : IObtenerIdComercioPorIdNetUserAD
    {
        private Contexto _contexto;

        public ObtenerIdComercioPorIdNetUserAD()
        {
            _contexto = new Contexto();
        }

        public int ObtenerIdComercio(Guid idNetUser)
        {
            int idComercio = _contexto.Usuarios.Where(usuario => usuario.IdNetUser == idNetUser).Select(usuario => usuario.IdComercio).FirstOrDefault();
            return idComercio;
        }
    }
}
