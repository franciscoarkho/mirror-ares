using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace CBB_ARES
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese enter para iniciar la tarea " + DateTime.Now.ToString());
            Console.ReadLine();
            PoblarDatos work = new PoblarDatos();
            //work.escribirLabs();
            //string fec1 = "";
            //string fec2 = "";
            //string codigoLabs = "";
            //Console.WriteLine("");
            //Console.WriteLine("Ingrese codigos de laboratorios de la lista, en caso de ingresar mas de uno ingrese ',' para separar.");
            //Console.WriteLine("En caso de ingresarlos todos solo marque 0");
            //codigoLabs = Console.ReadLine();
            //Console.WriteLine("fecha 1 mm/dd/aaaa");
            //fec1 = Console.ReadLine();
            //Console.WriteLine("fecha 2 mm/dd/aaaa");
            //fec2 = Console.ReadLine();
            //work.procesar(fec1, fec2, codigoLabs);
            work.reescribirProbetas();
            Console.WriteLine("La tarea de migración a finalizado " + DateTime.Now.ToString());
            Console.ReadLine();
        }
    }
}
