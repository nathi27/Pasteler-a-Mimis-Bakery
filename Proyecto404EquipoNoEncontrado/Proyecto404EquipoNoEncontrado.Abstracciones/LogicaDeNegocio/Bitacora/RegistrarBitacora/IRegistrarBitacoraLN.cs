using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora
{
    public interface IRegistrarBitacoraLN
    {
        int Registrar(BitacoraDto bitacora);
    }
}
