using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.DetallesComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.DetallesComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.DetallesComercios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.DetallesComercios
{
    public class DetallesComerciosLN : IDetallesComerciosLN
    {
        private readonly IDetallesComerciosAD _detallesComerciosAD;
        public DetallesComerciosLN()
        {
            _detallesComerciosAD = new DetallesComerciosAD();
        }

        public ComercioDto ObtenerPorId(int id)
        {
            return _detallesComerciosAD.ObtenerPorId(id);
        }
    }
}