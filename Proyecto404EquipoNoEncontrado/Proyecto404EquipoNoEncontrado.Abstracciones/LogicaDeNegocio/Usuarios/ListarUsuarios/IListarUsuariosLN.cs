using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using System.Collections.Generic;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ListarUsuarios
{
    public interface IListarUsuariosLN
    {
        List<UsuarioDto> Obtener();
        UsuarioDto ObtenerPorId(int id);
    }
}