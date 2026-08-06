using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ObtenerUsuarioPorCorreo;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ObtenerUsuarioPorCorreo;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ObtenerUsuarioPorCorreo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.ObtenerUsuarioPorCorreo
{
    public class ObtenerUsuarioPorCorreoLN : IObtenerUsuarioPorCorreoLN
    {
        private readonly IObtenerUsuarioPorCorreoAD _obtenerUsuarioPorCorreoAD;

        public ObtenerUsuarioPorCorreoLN()
        {
            _obtenerUsuarioPorCorreoAD = new ObtenerUsuarioPorCorreoAD();
        }

        public UsuarioDto ObtenerPorCorreo(string correo)
        {
            return _obtenerUsuarioPorCorreoAD.ObtenerPorCorreo(correo);
        }
    }
}