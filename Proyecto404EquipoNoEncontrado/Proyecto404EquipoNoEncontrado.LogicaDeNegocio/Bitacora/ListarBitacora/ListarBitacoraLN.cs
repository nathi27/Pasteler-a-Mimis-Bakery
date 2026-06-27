using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Bitacora.ListarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.ListarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Bitacora.ListarBitacora;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.ListarBitacora
{
    public class ListarBitacoraLN : IListarBitacoraLN
    {
        private readonly IListarBitacoraAD _listarBitacoraAD;

        public ListarBitacoraLN()
        {
            _listarBitacoraAD = new ListarBitacoraAD();
        }

        public List<BitacoraDto> Obtener()
        {
            List<BitacoraDto> bitacora = _listarBitacoraAD.Obtener();
            return bitacora;
        }
    }
}
