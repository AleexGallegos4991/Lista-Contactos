using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaContactos
{
    public class Contactos
    {
        public string Nombre { get; set; }
        public int Numero { get; set; }
        public string Correo { get; set; }
        public int Opcion {  get; set; }

        List<Contactos> contactos = new List<Contactos>();

        public Contactos() { }
        public Contactos(string nombre, int numero, string correo)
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
                        Visualizar();
                        break;
                    case 2:
                        Agregar();
                        break;
                    case 3:
                        Buscar();
                        break;
                    case 4:
                        Eliminar();
                        break;
                    case 5:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        break;
                }
            }
        }
        public void Visualizar()
        {
            Console.WriteLine("\n*** Lista de contactos ***");
            foreach (var contacto in contactos)
            {
                Console.WriteLine($"Nombre: {contacto.Nombre} - Numero: {contacto.Numero} - Correo:{Correo}");
            }
        }
        public void Agregar()
        {
            Console.WriteLine("\n*** Agregar Contacto ***");
            Console.Write("Introduce el nombre: ");
            Nombre = Console.ReadLine();
            Console.Write("Introduce el numero: ");
            Numero = int.Parse(Console.ReadLine());
            Console.Write("Introduce el correo: ");
            Correo = Console.ReadLine();
            Contactos contacto = new Contactos(Nombre,Numero,Correo);
            contactos.Add(contacto);
            Console.WriteLine("Contacto agregado correctamente!\n");
        }
        public void Buscar()
        {
            Console.WriteLine("\n *** Buscar Contacto ***");
            Console.Write("Introduce el nombre del contacto a buscar: ");
            string contactoBuscar = Console.ReadLine();
            // Buscar contacto por nombre (ignorando mayúsculas/minúsculas)
            Contactos contactoEncontrado = contactos
                .FirstOrDefault(c => c.Nombre.Equals(contactoBuscar, StringComparison.OrdinalIgnoreCase));

            if (contactoEncontrado != null)
            {
                Console.WriteLine($"Contacto '{contactoEncontrado.Nombre}' encontrado.");
                Console.WriteLine($"Nombre: {contactoEncontrado.Nombre} - Numero: {contactoEncontrado.Numero} - Correo:{contactoEncontrado.Correo}");
            }
            else
            {
                Console.WriteLine("Contacto no encontrado.");
            }
        }
        public void Eliminar()
        {
            Console.WriteLine("\n *** Eliminar Contacto ***");
            Console.Write("Introduce el nombre del contacto a eliminar: ");
            string contactoEliminar = Console.ReadLine();
            // Buscar contacto por nombre (ignorando mayúsculas/minúsculas)
            Contactos contactoEncontrado = contactos
                .FirstOrDefault(c => c.Nombre.Equals(contactoEliminar, StringComparison.OrdinalIgnoreCase));

            if (contactoEncontrado != null)
            {
                contactos.Remove(contactoEncontrado);
                Console.WriteLine($"Contacto '{contactoEncontrado.Nombre}' eliminado.");
            }
            else
            {
                Console.WriteLine("Contacto no encontrado.");
            }
        }
    }
}
