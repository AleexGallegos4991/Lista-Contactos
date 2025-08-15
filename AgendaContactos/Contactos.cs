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
        public int Opcion {  get; set; }

        public Contactos() { }
        public Contactos(string nombre, string numero, string correo)
        {
            Nombre = nombre;
            Numero = numero;
            Correo = correo;
        }
        public void Menu()
        {
            while (Opcion != 5)
            {
                Console.WriteLine("\nSelecciona una opcion:\n" +
                    "1.Visualizar contactos\n" +
                    "2.Agregar contacto\n" +
                    "3.Buscar contacto\n" +
                    "4.Eliminar contacto\n" +
                    "5.SALIR");
                Console.Write("Opcion: ");
                Opcion = int.Parse(Console.ReadLine());
                switch (Opcion)
                {
                    case 1:
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                    case 5:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        break;
                }
            }
        }
        public void Agregar(List<Contactos> contactos)
        {
            Console.WriteLine("*** Agregar Contacto ***");
            Console.Write("Introduce el nombre: ");
            Nombre = Console.ReadLine();
            Console.Write("Introduce el numero: ");
            Numero = Console.ReadLine();
            Console.Write("Introduce el correo: ");
            Correo = Console.ReadLine();
            Contactos contacto = new Contactos(Nombre,Numero,Correo);
            contactos.Add(contacto);
            Console.WriteLine("Contacto agregado correctamente!\n");
        }
    }
}
