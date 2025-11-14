using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



// Numeros_AleatoriosT3/Arreglo.cs

namespace Numeros_AleatoriosT3
{
    public class Arreglo
    {
        private int[] arreglo;

        // Constructor que inicializa el arreglo con números aleatorios
        public Arreglo(int n)
        {
            arreglo = new int[n];
            Random rand = new Random();
            for (int i = 0; i < n; i++)
            {
                arreglo[i] = rand.Next(1, 101);  // Números aleatorios entre 1 y 100
            }
        }

        // Método para mostrar los elementos del arreglo
        public void MostrarElementos()
        {
            Console.WriteLine("Elementos del arreglo:");
            foreach (var item in arreglo)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        // Método para elevar los elementos a una potencia dada
        public void ElevarPotencia(int potencia)
        {
            Console.WriteLine($"Elementos elevados a la potencia {potencia}:");
            foreach (var item in arreglo)
            {
                Console.Write(Math.Pow(item, potencia) + " ");
            }
            Console.WriteLine();
        }

        // Método para modificar un valor en una posición específica
        public void ModificarValor(int posicion, int nuevoValor)
        {
            if (posicion >= 0 && posicion < arreglo.Length)
            {
                arreglo[posicion] = nuevoValor;
                Console.WriteLine($"Valor en la posición {posicion} modificado a {nuevoValor}.");
            }
            else
            {
                Console.WriteLine("Posición fuera de rango.");
            }
        }

        // Método para ordenar el arreglo en orden descendente usando el algoritmo de burbuja
        public void OrdenarDescendente()
        {
            for (int i = 0; i < arreglo.Length; i++)
            {
                for (int j = 0; j < arreglo.Length - i - 1; j++)
                {
                    if (arreglo[j] < arreglo[j + 1])
                    {
                        // Intercambio de valores
                        int temp = arreglo[j];
                        arreglo[j] = arreglo[j + 1];
                        arreglo[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("Elementos ordenados en orden descendente:");
            MostrarElementos();
        }
    }
}

