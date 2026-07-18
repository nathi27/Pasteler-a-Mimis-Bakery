using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ContarCajasActivasPorComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ContarCajasActivasPorComercio
{
    public class ContarCajasActivasPorComercioAD : IContarCajasActivasPorComercioAD
    {
        private readonly Contexto elContexto;

        public ContarCajasActivasPorComercioAD()
        {
            elContexto = new Contexto();
        }

        public int ContarCajasActivasPorComercio(int idComercio)
        {
            int cantidadCajasActivas = elContexto.Cajas
                .Count(laCaja => laCaja.IdComercio == idComercio && laCaja.Estado);
            return cantidadCajasActivas;
        }
    }
}
