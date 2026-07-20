using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ContarCajasActivasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ContarCajasActivasPorComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ContarCajasActivasPorComercio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ContarCajasActivasPorComercio
{
    public class ContarCajasActivasPorComercioLN : IContarCajasActivasPorComercioLN
    {
        private readonly IContarCajasActivasPorComercioAD _contarCajasActivasPorComercioAD;

        public ContarCajasActivasPorComercioLN()
        {
            _contarCajasActivasPorComercioAD = new ContarCajasActivasPorComercioAD();
        }

        public int ContarCajasActivasPorComercio(int idComercio)
        {
            if (idComercio <= 0)
                throw new ArgumentException("El ID del comercio debe ser mayor a cero.");

            return _contarCajasActivasPorComercioAD.ContarCajasActivasPorComercio(idComercio);
        }
    }
}
