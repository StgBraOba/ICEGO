using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Usuarios
    {
        public int ID_Usuario { get; set; }
        public int ID_Rol { get; set; }

        public int ID_Tipo_Estado { get; set; }
        public int ID_datos_personales { get; set; }

        public string Correo { get; set; }

        public string Contrasena { get; set; }

        public DateTime Fecha_Creacion { get; set; }
        public int ID_Creador { get; set; }

        public DateTime Fecha_Modificacion { get; set; }
    }
}
