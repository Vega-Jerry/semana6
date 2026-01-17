using System;

using System.Collections.Generic;

public class Nodo

{

    public int Valor { get; set; }

    public Nodo Siguiente { get; set; }

    public Nodo(int valor)

    {

        Valor = valor;

        Siguiente = null;

    }

}

public class ListaEnlazada

{

    public Nodo Cabeza { get; set; }

    public ListaEnlazada()

    {

        Cabeza = null;

    }

    public void Agregar(int valor)

    {

        Nodo nuevoNodo = new Nodo(valor);

        if (Cabeza == null)

        {

            Cabeza = nuevoNodo;

        }

        else

        {

            Nodo actual = Cabeza;

            while (actual.Siguiente != null)

            {

                actual = actual.Siguiente;

            }

            actual.Siguiente = nuevoNodo;

        }

    }

    public void EliminarFueraDeRango(int min, int max)

    {

        Nodo actual = Cabeza;

        Nodo anterior = null;

        while (actual != null)

        {

            if (actual.Valor < min || actual.Valor > max)

            {

                if (anterior == null)

                {

                    // El nodo a eliminar es la cabeza de la lista

                    Cabeza = actual.Siguiente;

                    actual = Cabeza; // Avanzar al nuevo cabeza

                }

                else

                {

                    // El nodo a eliminar está en medio o al final de la lista

                    anterior.Siguiente = actual.Siguiente;

                    actual = actual.Siguiente; // Avanzar al siguiente nodo

                }

            }

            else

            {

                // El nodo está dentro del rango, avanzar

                anterior = actual;

                actual = actual.Siguiente;

            }

        }

    }

    public void ImprimirLista()

    {

        Nodo actual = Cabeza;

        while (actual != null)

        {

            Console.Write(actual.Valor + " ");

            actual = actual.Siguiente;

        }

        Console.WriteLine();

    }

}

public class Program

{

    public static void Main(string[] args)

    {

        ListaEnlazada lista = new ListaEnlazada();

        Random random = new Random();

        // Crear la lista enlazada con 50 números aleatorios

        for (int i = 0; i < 50; i++)

        {

            lista.Agregar(random.Next(1, 1000)); // Generar números entre 1 y 999

        }

        Console.WriteLine("Lista original:");

        lista.ImprimirLista();

        // Leer el rango de valores desde el teclado

        Console.Write("Ingrese el valor mínimo del rango: ");

        int min = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el valor máximo del rango: ");

        int max = int.Parse(Console.ReadLine());

        // Eliminar los nodos fuera del rango

        lista.EliminarFueraDeRango(min, max);

        Console.WriteLine("Lista después de eliminar los nodos fuera del rango:");

        lista.ImprimirLista();

    }

}
