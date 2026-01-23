using System;
using System.Collections.Generic;

class TorresDeHanoi
{
    static void MoverDiscos(
        int n,
        Stack<int> origen,
        Stack<int> destino,
        Stack<int> auxiliar,
        string nombreOrigen,
        string nombreDestino,
        string nombreAuxiliar)
    {
        if (n == 1)
        {
            int disco = origen.Pop();
            destino.Push(disco);
            Console.WriteLine($"Mover disco {disco} de {nombreOrigen} a {nombreDestino}");
            return;
        }

        MoverDiscos(n - 1, origen, auxiliar, destino, nombreOrigen, nombreAuxiliar, nombreDestino);

        int discoMovido = origen.Pop();
        destino.Push(discoMovido);
        Console.WriteLine($"Mover disco {discoMovido} de {nombreOrigen} a {nombreDestino}");

        MoverDiscos(n - 1, auxiliar, destino, origen, nombreAuxiliar, nombreDestino, nombreOrigen);
    }

    static void Main()
    {
        int discos = 3;

        Stack<int> torreA = new Stack<int>();
        Stack<int> torreB = new Stack<int>();
        Stack<int> torreC = new Stack<int>();

        for (int i = discos; i >= 1; i--)
        {
            torreA.Push(i);
        }

        MoverDiscos(discos, torreA, torreC, torreB, "A", "C", "B");
    }
}
