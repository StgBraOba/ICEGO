using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTos
{
    public class DatosPersonalesDTos
    {
        public int ID_Dato_personal { get; set; }
        public string Primer_nombre { get; set; }

        public string Segundo_nombre { get; set; }
        public string Primer_apellido { get; set; }

        public string Segundo_apellido { get; set; }

        public DateOnly? Fecha_Cumpleanos { get; set; }

        public int Edad { get; set; }
        public string Departamento { get; set; }
        public string Ubicacion { get; set; }
        public DateTime Fecha_Creacion { get; set; }
        public DateTime Fecha_Modificacion { get; set; }
    }
}
