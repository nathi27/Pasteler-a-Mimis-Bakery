using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ObtenerUsuarioPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ObtenerUsuarioPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ObtenerUsuarioPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.ObtenerUsuarioPorId
{
    public class ObtenerUsuarioPorIdLN : IObtenerUsuarioPorIdLN
    {
        private readonly IObtenerUsuarioPorIdAD _obtenerUsuarioPorIdAD;

        public ObtenerUsuarioPorIdLN()
        {
            _obtenerUsuarioPorIdAD = new ObtenerUsuarioPorIdAD();
        }

        public UsuarioDto ObtenerUsuarioPorId(int idUsuario)
        {
            UsuarioDto usuarioEnBd = _obtenerUsuarioPorIdAD.ObtenerUsuarioPorId(idUsuario);

            if (usuarioEnBd == null)
            {
                return null;
            }
            else
            {
                usuarioEnBd.EstadoEnProsa = usuarioEnBd.Estado ? "Activo" : "Inactivo";
                return usuarioEnBd;
            }
        }
    }
}
