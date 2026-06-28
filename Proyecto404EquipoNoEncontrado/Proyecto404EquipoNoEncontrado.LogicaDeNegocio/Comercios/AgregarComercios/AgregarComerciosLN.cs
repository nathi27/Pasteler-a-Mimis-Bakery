/*using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.AgregarComercios
{
    public class AgregarComerciosLN: IAgregarComerciosLN
    {
        //private readonly IAgregarComerciosAD _agregarComerciosAD;
        private readonly IFecha _fechas;

        public AgregarComerciosLN() //costructor
        {
            // _agregarComerciosAD = new AgregarComerciosAD();
            //_fechas = new Fechas();
        }

        //Agregar metodo para agregar un nuevo repuesto al inventario
        public int Agregar(ComercioDto elComercioParaGuardar)
        {
            // Aquí iría la lógica para agregar el repuesto al inventario, como validaciones y acceso a datos.
            elComercioParaGuardar.fechaDeRegistro = _fechas.ObtenerFechaActual();
            elComercioParaGuardar.estado = ObtenerElEstado();
            elComercioParaGuardar.fechaDeModificacion = null;
            int cantidadDeDatosAfectados = _agregarComerciosAD.Agregar(elComercioParaGuardar);
            return cantidadDeDatosAfectados;
        }
        private bool ObtenerElEstado()
        {
            return true;

        }

    }
}
*/