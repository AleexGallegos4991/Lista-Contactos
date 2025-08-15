using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaContactos
{
    public class Contactos
    {
        public string Nombre { get; set; }
        public string Numero { get; set; }
        public string Correo { get; set; }

        public Contactos() { }
        public Contactos(string nombre, string numero, string correo)
        {
            Nombre = nombre;
            Numero = numero;
            Correo = correo;
        }
        
    }
}
