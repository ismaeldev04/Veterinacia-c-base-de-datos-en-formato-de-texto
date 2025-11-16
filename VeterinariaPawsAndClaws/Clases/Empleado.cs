using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinariaPawsAndClaws
{
    public class Empleado : Persona
    {
        public string usuario { get; set; }
        public string password { get; set; }
        public string rol { get; set; }

        public Empleado(string nombre, string telefono, string usuario, string password, string rol) : base(nombre, telefono)
        {
            this.usuario = usuario;
            this.password = password;
            this.rol = rol;
        }
    }
}
