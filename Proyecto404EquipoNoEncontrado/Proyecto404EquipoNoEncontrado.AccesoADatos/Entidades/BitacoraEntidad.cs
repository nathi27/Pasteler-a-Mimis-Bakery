using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades
{
    [Table("BITACORA")]
    public class BitacoraEntidad
    {
        /*
            Valores de la tabla BITACORA en la BD, hay que agregar el código:
            IdEvento INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            TablaDeEvento VARCHAR(20) NOT NULL,
            TipoDeEvento VARCHAR(20) NOT NULL,
            FechaDeEvento DATETIME NOT NULL,
            DescripcionDeEvento VARCHAR(MAX) NOT NULL,
            StackTrace VARCHAR(MAX) NOT NULL,
            DatosAnteriores VARCHAR(MAX) NULL,
            DatosPosteriores VARCHAR(MAX) NULL
         */
    }
}
