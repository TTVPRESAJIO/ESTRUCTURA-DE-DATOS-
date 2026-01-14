using System;

class Nodo
{
    public int Dato;
    public Nodo? Siguiente;

    public Nodo(int dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}

class ListaEnlazada
{
    private Nodo? cabeza;

    public void Agregar(int dato)
    {
        Nodo nuevo = new Nodo(dato);

        if (cabeza == null)
        {
            cabeza = nuevo;
        }
        else
        {
            Nodo actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevo;
        }
    }

    // Retorna el número de veces que aparece el dato
    public int BuscarDato(int valor)
    {
        int contador = 0;
        Nodo? actual = cabeza;

        while (actual != null)
        {
            if (actual.Dato == valor)
            {
                contador++;
            }
            actual = actual.Siguiente;
        }

        if (contador > 0)
        {
            Console.WriteLine($"El dato {valor} se encuentra {contador} veces en la lista.");
        }
        else
        {
            Console.WriteLine($"El dato {valor} no fue encontrado.");
        }

        return contador;
    }
}

class Program
{
    static void Main()
    {
        ListaEnlazada lista = new ListaEnlazada();
        lista.Agregar(5);
        lista.Agregar(10);
        lista.Agregar(5);
        lista.Agregar(20);

        int veces = lista.BuscarDato(5);
        Console.WriteLine("Retorno del método: " + veces);
    }
}
