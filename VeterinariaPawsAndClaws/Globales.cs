using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinariaPawsAndClaws
{
    public class Globales
    {
        static string workingDirectory = Environment.CurrentDirectory;
        public static string DIRECTORIO_LOCAL = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        //public static string DIRECTORIO_LOCAL = Directory.GetParent(workingDirectory).Parent.Parent.FullName;
        public static string RUTA_EMPLEADO = "\\empleado.txt";
        public static string RUTA_LOG = "\\log.txt";
        public static string RUTA_FOTO = "\\foto.txt";
        public static string RUTA_HISTORIA_CLINICA = "\\historia.txt";
        public static string RUTA_CLIENTES = "\\clientes.txt";
        public static string RUTA_SERVICIOS = "\\servicios.txt";
        public static string RUTA_VENTAS = "\\ventas.txt";
        public static string RUTA_IMAGENES = "\\imagenes";
    }
}
