using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ObtenerUsuarioPorCorreo
{
    public interface IObtenerUsuarioPorCorreoLN
    {
        UsuarioDto ObtenerPorCorreo(string correo);
    }
}