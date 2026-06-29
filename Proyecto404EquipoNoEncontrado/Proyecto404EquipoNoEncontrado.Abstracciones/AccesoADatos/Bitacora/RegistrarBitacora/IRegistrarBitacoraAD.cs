using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Bitacora.RegistrarBitacora
{
    public interface IRegistrarBitacoraAD
    {
        int Registrar(BitacoraDto bitacora);
    }
}
