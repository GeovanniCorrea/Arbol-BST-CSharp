using System;

// Nodo del árbol
class Nodo
{
    public int valor;
    public Nodo izquierdo, derecho;

    public Nodo(int valor)
    {
        this.valor = valor;
        izquierdo = derecho = null;
    }
}

// Árbol
class Arbol
{
    Nodo raiz;

    public void Insertar(int valor)
    {
        raiz = InsertarRec(raiz, valor);
    }

    private Nodo InsertarRec(Nodo nodo, int valor)
    {
        if (nodo == null)
            return new Nodo(valor);

        if (valor < nodo.valor)
            nodo.izquierdo = InsertarRec(nodo.izquierdo, valor);
        else if (valor > nodo.valor)
            nodo.derecho = InsertarRec(nodo.derecho, valor);

        return nodo;
    }

    public bool Buscar(int valor)
    {
        return BuscarRec(raiz, valor);
    }

    private bool BuscarRec(Nodo nodo, int valor)
    {
        if (nodo == null) return false;
        if (nodo.valor == valor) return true;

        return valor < nodo.valor
            ? BuscarRec(nodo.izquierdo, valor)
            : BuscarRec(nodo.derecho, valor);
    }

    public Nodo EliminarRec(Nodo nodo, int valor)
    {
        if (nodo == null) return nodo;

        if (valor < nodo.valor)
            nodo.izquierdo = EliminarRec(nodo.izquierdo, valor);
        else if (valor > nodo.valor)
            nodo.derecho = EliminarRec(nodo.derecho, valor);
        else
        {
            if (nodo.izquierdo == null && nodo.derecho == null)
                return null;

            if (nodo.izquierdo == null)
                return nodo.derecho;

            if (nodo.derecho == null)
                return nodo.izquierdo;

            nodo.valor = MinimoDesde(nodo.derecho);
            nodo.derecho = EliminarRec(nodo.derecho, nodo.valor);
        }

        return nodo;
    }

    public void Eliminar(int valor)
    {
        raiz = EliminarRec(raiz, valor);
    }

    public void Inorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Inorden(nodo.izquierdo);
            Console.Write(nodo.valor + " ");
            Inorden(nodo.derecho);
        }
    }

    public void Preorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Console.Write(nodo.valor + " ");
            Preorden(nodo.izquierdo);
            Preorden(nodo.derecho);
        }
    }

    public void Postorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Postorden(nodo.izquierdo);
            Postorden(nodo.derecho);
            Console.Write(nodo.valor + " ");
        }
    }

    public Nodo ObtenerRaiz()
    {
        return raiz;
    }

    public int Minimo()
    {
        Nodo actual = raiz;
        while (actual.izquierdo != null)
            actual = actual.izquierdo;

        return actual.valor;
    }

    public int Maximo()
    {
        Nodo actual = raiz;
        while (actual.derecho != null)
            actual = actual.derecho;

        return actual.valor;
    }

    public int Altura(Nodo nodo)
    {
        if (nodo == null)
            return -1;

        int izq = Altura(nodo.izquierdo);
        int der = Altura(nodo.derecho);

        return Math.Max(izq, der) + 1;
    }

    public void Limpiar()
    {
        raiz = null;
    }

    private int MinimoDesde(Nodo nodo)
    {
        while (nodo.izquierdo != null)
            nodo = nodo.izquierdo;

        return nodo.valor;
    }
}

// Programa principal
class Program
{
    static void Main(string[] args)
    {
        Arbol arbol = new Arbol();
        int opcion, valor;

        do
        {
            Console.WriteLine("\n--- MENÚ ÁRBOL BST ---");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Buscar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Inorden");
            Console.WriteLine("5. Preorden");
            Console.WriteLine("6. Postorden");
            Console.WriteLine("7. Mínimo");
            Console.WriteLine("8. Máximo");
            Console.WriteLine("9. Altura");
            Console.WriteLine("10. Limpiar árbol");
            Console.WriteLine("0. Salir");

            Console.Write("Opción: ");

            // Validación segura
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Ingrese un número válido");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Valor: ");
                    if (int.TryParse(Console.ReadLine(), out valor))
                        arbol.Insertar(valor);
                    else
                        Console.WriteLine("Valor inválido");
                    break;

                case 2:
                    Console.Write("Buscar: ");
                    if (int.TryParse(Console.ReadLine(), out valor))
                        Console.WriteLine(arbol.Buscar(valor) ? "Sí existe" : "No existe");
                    else
                        Console.WriteLine("Valor inválido");
                    break;

                case 3:
                    Console.Write("Eliminar: ");
                    if (int.TryParse(Console.ReadLine(), out valor))
                        arbol.Eliminar(valor);
                    else
                        Console.WriteLine("Valor inválido");
                    break;

                case 4:
                    arbol.Inorden(arbol.ObtenerRaiz());
                    Console.WriteLine();
                    break;

                case 5:
                    arbol.Preorden(arbol.ObtenerRaiz());
                    Console.WriteLine();
                    break;

                case 6:
                    arbol.Postorden(arbol.ObtenerRaiz());
                    Console.WriteLine();
                    break;

                case 7:
                    Console.WriteLine("Mínimo: " + arbol.Minimo());
                    break;

                case 8:
                    Console.WriteLine("Máximo: " + arbol.Maximo());
                    break;

                case 9:
                    Console.WriteLine("Altura: " + arbol.Altura(arbol.ObtenerRaiz()));
                    break;

                case 10:
                    arbol.Limpiar();
                    Console.WriteLine("Árbol eliminado");
                    break;
            }

        } while (opcion != 0);

        Console.WriteLine("Presiona una tecla para salir...");
        Console.ReadKey();
    }
}