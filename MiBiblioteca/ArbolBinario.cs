using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiBiblioteca
{
    public class ArbolBinario
    {
        public Nodo RaizPrincipal = null;

        private void Insertar(ref Nodo raiz, int valor)
        {
            if (raiz == null)
            {
                Nodo nuevoDato = new Nodo();
                nuevoDato.dato = valor;
                raiz = nuevoDato;
                Console.WriteLine($"El dato: {raiz.dato} fue agregado.");
            }
            else
            {
                if (valor < raiz.dato)
                {
                    Insertar(ref raiz.izquierda, valor);

                } else if (valor > raiz.dato)
                {
                    Insertar(ref raiz.derecha, valor);
                }
                else
                {
                    Console.WriteLine("Dato duplicado. ");
                }
            }
        }
        public void insertar(int valor)
        {
            Insertar(ref RaizPrincipal, valor);
        }


        private void DibujarArbol(Nodo raiz, int nivel)
        {
            if (raiz != null)
            {
                DibujarArbol(raiz.derecha, nivel + 1);
                for (int i = 0; i < nivel; i++)
                {
                    Console.Write("   ");
                }
                Console.WriteLine(raiz.dato);
                DibujarArbol(raiz.izquierda, nivel + 1);
            }

        }
        public void dibujarArbol()
        {
            DibujarArbol(RaizPrincipal,0);
        }
        private void InOrden(Nodo raiz)
        {
            if (raiz != null)
            {
                InOrden(raiz.izquierda);
               ;
                InOrden(raiz.derecha);
            }
        }
        public void inOrden()
        {
            InOrden(RaizPrincipal);
        }
        private void PreOrden(Nodo raiz)
        {
            if (raiz != null)
            {
                Console.Write(raiz.dato + "_");
                PreOrden(raiz.izquierda);
                PreOrden(raiz.derecha);
            }
        }
        public void preOrden()
        {
            PreOrden(RaizPrincipal);
        }

        private void PostOrden(Nodo raiz)
        {
            if (raiz != null)
            {
                PostOrden(raiz.izquierda);
                PostOrden(raiz.derecha);
                Console.Write(raiz.dato +"_");
            }
        }
        public void postOrden()
        {
            PostOrden(RaizPrincipal);
        }
        private void BuscarDato(Nodo raiz, int buscar)
        {
            if (raiz == null)
            {
                Console.WriteLine("Dato no encontrado");
                return;
            }
            else
            {
                if (buscar < raiz.dato)
                {
                    BuscarDato(raiz.izquierda, buscar);
                }
                else if(buscar > raiz.dato)
                {
                    BuscarDato(raiz.derecha, buscar);
                }
                else
                {
                    Console.WriteLine($"Dato encontrado: {buscar}");
                }
            }
        }
        public void buscarDato(int buscar)
        {
            BuscarDato(RaizPrincipal, buscar);
        }
        private void BuscarMenor(Nodo raiz)
        {
            if (raiz.izquierda != null)
            {
                BuscarMenor(raiz.izquierda);
            }
            else
            {
                Console.WriteLine($"El menor del arbol es: {raiz.dato}");
            }
        }
        public void buscarMenor()
        {
            BuscarMenor(RaizPrincipal);
        }
        private void BuscarMayor(Nodo raiz)
        {
            if (raiz.derecha != null)
            {
                BuscarMayor(raiz.derecha);
            }
            else
            {
                Console.WriteLine($"El menor del arbol es: {raiz.dato}");
            }
        }
        public void buscarMayor()
        {
            BuscarMayor(RaizPrincipal);
        }

        private void Eliminar(ref Nodo raiz, int valor)
        {
            if (raiz == null)
            {
                Console.WriteLine("Dato no encontrado.");
                return;
            }

            if (valor < raiz.dato)
            {
                Eliminar(ref raiz.izquierda, valor);
            }
            else if (valor > raiz.dato)
            {
                Eliminar(ref raiz.derecha, valor);
            }
            else
            {
                // ¡Nodo encontrado!
                // Caso 1: No tiene hijo izquierdo
                if (raiz.izquierda == null)
                {
                    // Reemplaza el nodo actual con su hijo derecho (puede ser null)
                    raiz = raiz.derecha;
                }
                // Caso 2: No tiene hijo derecho
                else if (raiz.derecha == null)
                {
                    // Reemplaza el nodo actual con su hijo izquierdo
                    raiz = raiz.izquierda;
                }
                else
                {
                    // Caso 3: Tiene dos hijos

                    // Buscar el nodo más pequeño del subárbol derecho
                    Nodo temp = raiz.derecha;
                    while (temp.izquierda != null)
                    {
                        temp = temp.izquierda;
                    }
                    // Reemplazar el valor actual con el menor encontrado
                    raiz.dato = temp.dato;

                    // Eliminar el nodo duplicado del subárbol derecho
                    Eliminar(ref raiz.derecha, temp.dato);
                }

                Console.WriteLine($"Dato eliminado: {valor}");
            }
        }
        public void eliminar(int valor)
        {
            Eliminar(ref RaizPrincipal, valor);
        }

    }

}
