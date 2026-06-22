/*using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas
{
    public class Fechas : IFecha
    {
        public Fechas() { }

        public DateTime ObtenerFechaActual()
        {
            int zonaHoraria = int.Parse(ConfigurationManager.AppSettings["ZonaHoraria"]);
            DateTime fechaActual = DateTime.UtcNow;
            return fechaActual.AddHours(zonaHoraria);
        } 
    } 
}
*/