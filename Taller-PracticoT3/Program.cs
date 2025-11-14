using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Taller_PracticoT3
{
    public class Arreglo
    {
        private int[] arreglo;

        // Constructor para inicializar el arreglo con n elementos aleatorios
        public Arreglo(int n)
        {
            arreglo = new int[n];
            Random rand = new Random();
            for (int i = 0; i < n; i++)
            {
                arreglo[i] = rand.Next(1, 101);  // Números aleatorios entre 1 y 100
            }
        }

        // Método para mostrar todos los elementos del arreglo
        public void MostrarElementos()
        {
            Console.WriteLine("Elementos del arreglo:");
            foreach (var item in arreglo)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        // Método para elevar los elementos a una potencia dada por el usuario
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

    class Program
    {
        static void Main(string[] args)
        {
            // Crear un arreglo con tamaño especificado por el usuario
            Console.Write("Ingrese el tamaño del arreglo: ");
            int n = int.Parse(Console.ReadLine());
            Arreglo arreglo = new Arreglo(n);  // Crear el objeto usando la clase Arreglo

            // Mostrar los elementos del arreglo
            arreglo.MostrarElementos();

            // Elevar los elementos a la potencia indicada por el usuario
            Console.Write("Ingresa la potencia a la que deseas elevar los elementos: ");
            int potencia = int.Parse(Console.ReadLine());
            arreglo.ElevarPotencia(potencia);

            // Modificar un valor en una posición específica
            Console.Write("Ingresa la posición (0 a {0}) que deseas modificar: ", n - 1);
            int posicion = int.Parse(Console.ReadLine());
            Console.Write("Ingresa el nuevo valor: ");
            int nuevoValor = int.Parse(Console.ReadLine());
            arreglo.ModificarValor(posicion, nuevoValor);

            // Ordenar los elementos en orden descendente
            arreglo.OrdenarDescendente();
        }
    }
}
