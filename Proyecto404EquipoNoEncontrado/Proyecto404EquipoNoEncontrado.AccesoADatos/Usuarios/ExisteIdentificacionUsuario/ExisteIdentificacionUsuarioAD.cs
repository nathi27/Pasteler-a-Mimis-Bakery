using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ExisteIdentificacionUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ExisteIdentificacionUsuario
{
    public class ExisteIdentificacionUsuarioAD : IExisteIdentificacionUsuarioAD
    {
        private readonly Contexto _contexto;
        private readonly IRegistrarBitacoraAD _registrarBitacoraAD;

        public ExisteIdentificacionUsuarioAD()
        {
            _contexto = new Contexto();
            _registrarBitacoraAD = new RegistrarBitacoraAD();
        }

        public bool ExisteIdentificacionUsuario(string identificacion, int? idUsuario = null)
        {
            bool existeIdentificacion = _contexto.Usuarios.Any(u => 
            u.Identificacion == identificacion &&
            u.IdUsuario != idUsuario);
            return existeIdentificacion;
        }
    }
}