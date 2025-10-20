using MiBiblioteca;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArbolBinario ABB = new ArbolBinario();

            ABB.insertar(15);
            ABB.insertar(9);
            ABB.insertar(6);
            ABB.insertar(14);
            ABB.insertar(13);
            ABB.insertar(20);
            ABB.insertar(17);
            ABB.insertar(19);
            Console.WriteLine("\n");

            Console.WriteLine("ARBOL BINARIO");
            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Green;
            ABB.dibujarArbol();
            Console.WriteLine("\n");

            //Console.ForegroundColor= ConsoleColor.DarkCyan;
            //Console.WriteLine("Recorrdio InOrden");
            //ABB.inOrden();

            //Console.WriteLine("\n");
            //Console.ForegroundColor = ConsoleColor.Yellow;
            //Console.WriteLine("Recorrdio PreOrden");
            //ABB.preOrden();

            //Console.WriteLine("\n");
            //Console.ForegroundColor = ConsoleColor.DarkRed;
            //Console.WriteLine("Recorrdio PreOrden");
            //ABB.postOrden();

            //Console.WriteLine("\n");
            //Console.ForegroundColor = ConsoleColor.Blue;
            //Console.WriteLine("Ingresa el numero que deseas buscar. ");
            //int buscar = int.Parse(Console.ReadLine());
            //ABB.buscarDato(buscar);

            //Console.WriteLine("\n");
            //Console.ForegroundColor = ConsoleColor.Cyan;
            //Console.WriteLine(" NUMERO MENOR ");
            //ABB.buscarMenor();

            //Console.WriteLine("\n");
            //Console.ForegroundColor = ConsoleColor.Magenta;
            //Console.WriteLine(" NUMERO MAYOR");
            //ABB.buscarMayor();

            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Ingresa el nodo que quieres eliminar del arbol");
            int eliminar = int.Parse(Console.ReadLine());
            ABB.eliminar(eliminar);
            ABB.dibujarArbol();


            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
