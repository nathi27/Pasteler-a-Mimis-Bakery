using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ObtenerComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ObtenerComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ObtenerComercios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.ObtenerComercios
{
    public class ObtenerComerciosLN: IObtenerComerciosLN
    {
        private readonly IObtenerComerciosAD _obtenerElComercioAD; //dependencia
        public ObtenerComerciosLN() //costructor
        {
            _obtenerElComercioAD = new ObtenerComerciosAD(); //instancia de la dependencia
        }

        public List<ComercioDto> Obtener() //metodo para obtener el inventario
        {
            Log("Obteniendo el inventario...");
            List<ComercioDto> inventario = _obtenerElComercioAD.ObtenerComercios();
            return inventario;
        }

        private void Log(string mensaje)
        {
            Console.WriteLine($"[{nameof(ObtenerComerciosLN)}] {mensaje}");

        }
    }
}
