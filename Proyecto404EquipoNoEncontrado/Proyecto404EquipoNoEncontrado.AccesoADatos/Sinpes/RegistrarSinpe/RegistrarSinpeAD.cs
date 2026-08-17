using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Sinpes.RegistrarSinpe
{
    public class RegistrarSinpeAD : IRegistrarSinpeAD
    {
        private readonly Contexto _contexto;

        public RegistrarSinpeAD()
        {
            _contexto = new Contexto();
        }

        public int RegistrarSinpe (SinpeDto sinpeParaGuardar)
        {
            SinpeEntidad sinpeEntidad = MapearADominio(sinpeParaGuardar);
            _contexto.Sinpes.Add(sinpeEntidad);
            _contexto.SaveChanges();
            int idSinpeRegistrado = sinpeEntidad.IdSinpe;
            return idSinpeRegistrado;
        }

        private SinpeEntidad MapearADominio(SinpeDto sinpeParaGuardar)
        {
            return new SinpeEntidad
            {
                TelefonoOrigen = sinpeParaGuardar.TelefonoOrigen,
                NombreOrigen = sinpeParaGuardar.NombreOrigen,
                TelefonoDestinatario = sinpeParaGuardar.TelefonoDestinatario,
                NombreDestinatario = sinpeParaGuardar.NombreDestinatario,
                Monto = sinpeParaGuardar.Monto,
                Descripcion = sinpeParaGuardar.Descripcion,
                FechaDeRegistro = sinpeParaGuardar.FechaDeRegistro,
                Estado = sinpeParaGuardar.Estado
            };
        }
    }
}