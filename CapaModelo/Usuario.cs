using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class Usuarios
    {
        public int IdUsuario { get; set; }
        public string Nombres { get; set; }
        public string Clave { get; set; }
        public string Fecha { get; set; }
        public int IdArea { get; set; }
        public string Area { get; set; }
    }

    public class Area
    {
        public int IdArea { get; set; }
        public string Nombre { get; set; }
    }
}
