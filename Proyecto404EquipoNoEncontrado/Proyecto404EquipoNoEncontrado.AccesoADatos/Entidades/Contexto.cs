using Proyecto404EquipoNoEncontrado.AccesoADatos.Configuracion;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades
{
    public class Contexto : DbContext
    {
        public Contexto()
            : base(ConfiguracionDB.ObtenerConexion())
        {
            Database.SetInitializer<Contexto>(null);
        }

        public DbSet<ComercioEntidad> Comercios { get; set; }
        public DbSet<CajasEntidad> Cajas { get; set; }
        public DbSet<SinpeEntidad> Sinpes { get; set; }
        public DbSet<BitacoraEntidad> Bitacora { get; set; }
    }
}
