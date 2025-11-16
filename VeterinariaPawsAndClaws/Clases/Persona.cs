using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinariaPawsAndClaws
{
    public class Persona
    {
        public string nombre { get; set; }
        public string telefono { get; set; }

        public Persona(string nombre, string telefono)
        {
            this.nombre = nombre;
            this.telefono = telefono;
        }
    }
}
