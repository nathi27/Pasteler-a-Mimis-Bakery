using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ListarUsuarios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ListarUsuarios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ListarUsuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.ListarUsuarios
{
    public class ListarUsuariosLN : IListarUsuariosLN
    {
        private readonly IListarUsuariosAD _listarUsuariosAD;

        public ListarUsuariosLN()
        {
            _listarUsuariosAD = new ListarUsuariosAD();
        }

        public List<UsuarioDto> ObtenerUsuarios(int idComercio)
        {
            List<UsuarioDto> usuariosEnBd = _listarUsuariosAD.ObtenerUsuarios(idComercio);

            foreach (UsuarioDto usuario in usuariosEnBd)
            {
                usuario.EstadoEnProsa = ObtenerEstadoEnProsa(usuario.Estado);
            }

            return usuariosEnBd;
        }

        private string ObtenerEstadoEnProsa(bool estado)
        {
            switch (estado)
            {
                case false:
                    return "Inactivo";
                case true:
                    return "Activo";
                default:
                    return "Desconocido";
            }
        }
    }
}