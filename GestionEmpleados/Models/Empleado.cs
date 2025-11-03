using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using System;

namespace GestionEmpleados.Models
{
    [Table("empleados")]
    public class Empleado
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull, MaxLength(100)]
        public string Nombre { get; set; }

        [NotNull]
        public DateTime Fecha_ingreso { get; set; }

        [NotNull, MaxLength(50)]
        public string Puesto { get; set; }

        [NotNull, MaxLength(100)]
        public string Correo { get; set; }

        // Foto almacenada en Base64
        public string Foto { get; set; }

        // Propiedad computada para mostrar la fecha formateada
        public string FechaIngresoFormateada => Fecha_ingreso.ToString("dd/MM/yyyy");
    }
}
