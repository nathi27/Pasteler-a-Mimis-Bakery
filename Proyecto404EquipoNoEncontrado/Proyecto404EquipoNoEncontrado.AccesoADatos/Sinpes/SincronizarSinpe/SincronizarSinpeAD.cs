using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Sinpes.SincronizarSinpe;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Sinpes.SincronizarSinpe
{
    public class SincronizarSinpeAD : ISincronizarSinpeAD
    {
        private readonly Contexto _contexto;

        public SincronizarSinpeAD()
        {
            _contexto = new Contexto();
        }

        public int Sincronizar(int idSinpe)
        {
            SinpeEntidad sinpeExistente = _contexto.Sinpes.Where(sinpeEnBd => sinpeEnBd.IdSinpe == idSinpe).FirstOrDefault();

            if (sinpeExistente != null)
            {
                sinpeExistente.Estado = true;
                int cantidadRegistrosAfectados = _contexto.SaveChanges();
                return cantidadRegistrosAfectados;
            }
            return 0;
        }
    }
}
