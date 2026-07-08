using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Roles
    {
        public int ID_Rol { get; set; }

        public string Rol {  get; set; }

        public string Descripcion { get; set; }

        public string Estado { get; set; }

        public DateTime Fecha_Creacion { get; set; }

        public int ID_Creador { get; set; }

        public DateTime Fecha_Modificacion { get; set; }
    }
}
