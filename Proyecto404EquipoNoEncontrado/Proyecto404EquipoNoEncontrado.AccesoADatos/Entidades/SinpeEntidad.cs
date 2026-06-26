using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades
{
    [Table("SINPE")]
    public class SinpeEntidad
    {
        /*
            Valores de la tabla SINPE en la BD, hay que agregar el código:
            IdSinpe INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            TelefonoOrigen VARCHAR(10) NOT NULL,
            NombreOrigen VARCHAR(200) NOT NULL,
            TelefonoDestinatario VARCHAR(10) NOT NULL,
            NombreDestinatario VARCHAR(200) NOT NULL,
            Monto DECIMAL(18,2) NOT NULL,
            Descripcion VARCHAR(50) NULL,
            FechaDeRegistro DATETIME NOT NULL,
            Estado BIT NOT NULL DEFAULT 0
         */
    }
}
