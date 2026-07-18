using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ListarUsuarios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ListarUsuarios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ListarUsuarios;
using System.Collections.Generic;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.ListarUsuarios
{
    public class ListarUsuariosLN : IListarUsuariosLN
    {
        private readonly IListarUsuariosAD _listarUsuariosAD;

        public ListarUsuariosLN()
        {
            _listarUsuariosAD = new ListarUsuariosAD();
        }

        public List<UsuarioDto> Obtener()
        {
            var usuarios = _listarUsuariosAD.Obtener();

            foreach (var usuario in usuarios)
            {
                usuario.EstadoEnProsa = usuario.Estado ? "Activo" : "Inactivo";
            }

            return usuarios;
        }

        public UsuarioDto ObtenerPorId(int id)
        {
            var usuario = _listarUsuariosAD.ObtenerPorId(id);

            if (usuario != null)
            {
                usuario.EstadoEnProsa = usuario.Estado ? "Activo" : "Inactivo";
            }

            return usuario;
        }
    }
}
