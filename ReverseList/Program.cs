using System.Collections;
using System.ComponentModel;
List<int> Listaa = new List<int> { -3, 0, 5, -1, 8 };

Console.WriteLine("Lista antes de revertir: ");
foreach (int num in Listaa)
{
    Console.Write(num + " ");
}

static void ReverseList(List<int> list)
{
    // Inicializamos dos índices, uno para el inicio de la lista (izq) y otro para el final de la lista (derecha)
    // El índice izq comienza en 0, que es la posición del primer elemento de la lista
    // El índice derecha comienza en list.Count - 1, que es la posición del último elemento de la lista
    int izq = 0;
    int derecha = list.Count - 1;
    while (izq < derecha)
    {
        // Intercambiamos los elementos en las posiciones izq y derecha
        int temp = list[izq];
        //Le asignamos el valor del elemento en la posición derecha al elemento en la posición izq
        list[izq] = list[derecha];
        // Le asignamos el valor del elemento en la posición izq (almacenado en temp) al elemento en la posición derecha
        list[derecha] = temp;
        // Aumentamos y disminuimos los índices para continuar con el siguiente par de elementos
        izq++;
        derecha--;
    }


}

ReverseList(Listaa);

Console.WriteLine("\nLista después de revertida: ");
foreach (int num in Listaa){
        Console.Write(num + " ");
}



