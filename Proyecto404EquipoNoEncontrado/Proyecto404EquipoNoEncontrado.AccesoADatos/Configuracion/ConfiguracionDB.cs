using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Configuracion
{
    internal static class ConfiguracionDB
    {
        public static string ObtenerConexion()
        {
            var server = Environment.GetEnvironmentVariable("DB_SERVER");

            if (string.IsNullOrEmpty(server))
            {
                server = ".";
            }

            return $"Server={server};Database=PROYECTO_404EquipoNoEncontrado;Integrated Security=true;";
        }
    }
}
