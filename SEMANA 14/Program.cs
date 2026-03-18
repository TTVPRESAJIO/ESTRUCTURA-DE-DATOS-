using System;

class Nodo
{
    public int Valor;
    public Nodo Izquierda;
    public Nodo Derecha;

    public Nodo(int valor)
    {
        Valor = valor;
        Izquierda = Derecha = null;
    }
}

class ArbolBST
{
    public Nodo Raiz;

    // INSERTAR
    public Nodo Insertar(Nodo raiz, int valor)
    {
        if (raiz == null)
            return new Nodo(valor);

        if (valor < raiz.Valor)
            raiz.Izquierda = Insertar(raiz.Izquierda, valor);
        else
            raiz.Derecha = Insertar(raiz.Derecha, valor);

        return raiz;
    }

    // BUSCAR
    public bool Buscar(Nodo raiz, int valor)
    {
        if (raiz == null) return false;
        if (raiz.Valor == valor) return true;

        if (valor < raiz.Valor)
            return Buscar(raiz.Izquierda, valor);
        else
            return Buscar(raiz.Derecha, valor);
    }

    // MINIMO
    public int Minimo(Nodo raiz)
    {
        while (raiz.Izquierda != null)
            raiz = raiz.Izquierda;
        return raiz.Valor;
    }

    // MAXIMO
    public int Maximo(Nodo raiz)
    {
        while (raiz.Derecha != null)
            raiz = raiz.Derecha;
        return raiz.Valor;
    }

    // ELIMINAR
    public Nodo Eliminar(Nodo raiz, int valor)
    {
        if (raiz == null) return raiz;

        if (valor < raiz.Valor)
            raiz.Izquierda = Eliminar(raiz.Izquierda, valor);
        else if (valor > raiz.Valor)
            raiz.Derecha = Eliminar(raiz.Derecha, valor);
        else
        {
            if (raiz.Izquierda == null)
                return raiz.Derecha;
            else if (raiz.Derecha == null)
                return raiz.Izquierda;

            raiz.Valor = Minimo(raiz.Derecha);
            raiz.Derecha = Eliminar(raiz.Derecha, raiz.Valor);
        }

        return raiz;
    }

    // RECORRIDOS
    public void InOrden(Nodo raiz)
    {
        if (raiz != null)
        {
            InOrden(raiz.Izquierda);
            Console.Write(raiz.Valor + " ");
            InOrden(raiz.Derecha);
        }
    }

    public void PreOrden(Nodo raiz)
    {
        if (raiz != null)
        {
            Console.Write(raiz.Valor + " ");
            PreOrden(raiz.Izquierda);
            PreOrden(raiz.Derecha);
        }
    }

    public void PostOrden(Nodo raiz)
    {
        if (raiz != null)
        {
            PostOrden(raiz.Izquierda);
            PostOrden(raiz.Derecha);
            Console.Write(raiz.Valor + " ");
        }
    }

    // ALTURA
    public int Altura(Nodo raiz)
    {
        if (raiz == null) return -1;

        int izq = Altura(raiz.Izquierda);
        int der = Altura(raiz.Derecha);

        return Math.Max(izq, der) + 1;
    }

    // LIMPIAR
    public void Limpiar()
    {
        Raiz = null;
    }
}

class Program
{
    static void Main()
    {
        ArbolBST arbol = new ArbolBST();
        int opcion, valor;

        do
        {
            Console.WriteLine("\n===== ARBOL BST =====");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Buscar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Recorridos");
            Console.WriteLine("5. Minimo y Maximo");
            Console.WriteLine("6. Altura");
            Console.WriteLine("7. Limpiar arbol");
            Console.WriteLine("0. Salir");

            Console.Write("Opcion: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Valor: ");
                    valor = int.Parse(Console.ReadLine());
                    arbol.Raiz = arbol.Insertar(arbol.Raiz, valor);
                    break;

                case 2:
                    Console.Write("Valor: ");
                    valor = int.Parse(Console.ReadLine());
                    Console.WriteLine(arbol.Buscar(arbol.Raiz, valor) ? "Encontrado" : "No encontrado");
                    break;

                case 3:
                    Console.Write("Valor: ");
                    valor = int.Parse(Console.ReadLine());
                    arbol.Raiz = arbol.Eliminar(arbol.Raiz, valor);
                    break;

                case 4:
                    Console.WriteLine("InOrden:");
                    arbol.InOrden(arbol.Raiz);
                    Console.WriteLine("\nPreOrden:");
                    arbol.PreOrden(arbol.Raiz);
                    Console.WriteLine("\nPostOrden:");
                    arbol.PostOrden(arbol.Raiz);
                    Console.WriteLine();
                    break;

                case 5:
                    Console.WriteLine("Min: " + arbol.Minimo(arbol.Raiz));
                    Console.WriteLine("Max: " + arbol.Maximo(arbol.Raiz));
                    break;

                case 6:
                    Console.WriteLine("Altura: " + arbol.Altura(arbol.Raiz));
                    break;

                case 7:
                    arbol.Limpiar();
                    Console.WriteLine("Arbol eliminado");
                    break;
            }

        } while (opcion != 0);
    }
}
