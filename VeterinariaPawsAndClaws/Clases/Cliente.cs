using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VeterinariaPawsAndClaws
{
    public class Cliente : Persona
    {
        public string ci { get; set; }
        public Cliente(string nombre, string telefono, string ci) : base(nombre, telefono)
        {
            this.ci = ci;
        }
        public bool guardarCliente(Cliente cliente)
        {
            List<string> dbClientes = leerClientes();
            //valido si el cliente ya esta registrado en la db
            foreach (var item in dbClientes)
            {
                if (int.Parse(item.Split(';')[3]) == int.Parse(cliente.ci)) {
                    return false;
                }
            }
            //asigno el ultimo id a mi variable aux id
            int id = int.Parse(obtenerIdCliente(dbClientes));
            id += 1;
            //leo el archivo y añado el nuevo archivo a la bd de clientes
            dbClientes.Add(id + ";" + cliente.nombre + ";" + cliente.telefono + ";" + cliente.ci);

            StreamWriter newDbClientes = File.CreateText(Globales.DIRECTORIO_LOCAL + Globales.RUTA_CLIENTES);
            foreach (var x in dbClientes)
            {
                newDbClientes.WriteLine(x);
            };
            newDbClientes.Close();
            return true;

        }
        public static List<string> leerClientes()
        {
            //leo los datos de mi archivo
            List<string> db = File.ReadAllLines(Globales.DIRECTORIO_LOCAL + Globales.RUTA_CLIENTES).ToList();
            return db;
        }
        public string obtenerIdCliente(List<string> bd)
        {//obtengo el id del ultimo registro de mi bloc de notas
            string id = "";
            if (bd.Count > 0)
            {
                foreach (var item in bd)
                {
                    id = item[0].ToString();
                }
            }
            else
            {
                //si es que mi bd esta vacia devuelvo id de 0
                return "0";
            }
            //devuelvo el id del ultimo registro
            return id;
        }
        public static string obtenerClienteById(string id)
        {
            string clienteEncontrado = "";
            using (StreamReader sr = new StreamReader(Globales.DIRECTORIO_LOCAL + Globales.RUTA_CLIENTES))
            {
                string cliente;
                //leo los datos linea por linea
                while ((cliente = sr.ReadLine()) != null)
                {
                    int idObj = int.Parse(cliente.Split(';')[0]);
                    if (idObj == int.Parse(id))
                    {
                        clienteEncontrado = cliente;    
                    }
                }
            }
            return clienteEncontrado;
        }
        public static string obtenerClienteByCi(string id)
        {
            string clienteEncontrado = "";
            using (StreamReader sr = new StreamReader(Globales.DIRECTORIO_LOCAL + Globales.RUTA_CLIENTES))
            {
                string cliente;
                //leo los datos linea por linea
                while ((cliente = sr.ReadLine()) != null)
                {
                    int idObj = int.Parse(cliente.Split(';')[3]);
                    if (idObj == int.Parse(id))
                    {
                        clienteEncontrado = cliente;
                    }
                }
            }
            return clienteEncontrado;
        }
    }
}
