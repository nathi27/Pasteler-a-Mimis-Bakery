using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.RegistrarUsuario
{
    public interface IRegistrarUsuarioAD
    {
        int Registrar(UsuarioDto usuario);
        bool ExisteIdentificacion(string identificacion);
    }
}