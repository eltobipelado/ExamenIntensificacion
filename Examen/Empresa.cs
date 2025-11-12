using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen
{
    public class Empresa
    {
        public string Nombre { get; set; }
        public List<EmpleadoAdministrativo> EmpleadoAdministrativos { get; set; } = new();
        public List<EmpleadoProduccion> EmpleadoProducciones { get; set; } = new();

    }
}
