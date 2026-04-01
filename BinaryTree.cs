using System;

public class Node
{
    public int Value;
    public Node Left, Right;
    
    // Mejora LLM: Se introdujo la propiedad 'Height' para permitir operaciones
    // de balanceo tipo AVL, garantizando que ninguna rama se degrade a O(n).
    public int Height;

    public Node(int value)
    {
        Value = value;
        Left = Right = null;
        Height = 1; // Mejora LLM: Altura inicializada correctamente para el nuevo esquema de balanceo.
    }
}

public class BinaryTree
{
    public Node Root;

    // Mejora LLM: Funcionalidad de Búsqueda eficiente.
    // En lugar de hacer una búsqueda recursiva que podría causar StackOverflow
    // y sumar latencia, el LLM sugirió una iteración limpia O(log n).
    public Node Search(int value)
    {
        Node current = Root;
        while (current != null)
        {
            if (value == current.Value) return current;
            else if (value < current.Value) current = current.Left;
            else current = current.Right;
            // Mejora LLM: Mejoras de memoria y rendimiento (menor uso del stack, tiempo real menor).
        }
        return null;
    }

    // Mejora LLM: Métodos auxiliares para la lógica del cálculo de balanceo.
    private int GetHeight(Node node) => node == null ? 0 : node.Height;
    private int GetBalance(Node node) => node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);

    // Mejora LLM: Operaciones de rotación para mantener el Árbol Equilibrado.
    private Node RightRotate(Node y)
    {
        Node x = y.Left;
        Node T2 = x.Right;

        x.Right = y;
        y.Left = T2;

        y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;
        x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;

        return x;
    }

    private Node LeftRotate(Node x)
    {
        Node y = x.Right;
        Node T2 = y.Left;

        y.Left = x;
        x.Right = T2;

        x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;
        y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;

        return y;
    }

    // Mejora LLM: Inserción modificada con evaluación de balance estricta.
    public void Insert(int value)
    {
        Root = InsertRecursive(Root, value);
    }

    // Mejora LLM: Optimización recursiva. La lógica retorna a sí misma solo cuando
    // requiere reorganizar los sub-árboles y asigna el peso al salir de la recursión.
    private Node InsertRecursive(Node node, int value)
    {
        if (node == null) return new Node(value);

        if (value < node.Value) node.Left = InsertRecursive(node.Left, value);
        else if (value > node.Value) node.Right = InsertRecursive(node.Right, value);
        else return node; // Mejora LLM: Omite inserciones redundantes y retornos inncesarios.

        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
        int balance = GetBalance(node);

        // Mejora LLM: Identificar rotaciones lógicas.
        if (balance > 1 && value < node.Left.Value) return RightRotate(node);
        if (balance < -1 && value > node.Right.Value) return LeftRotate(node);

        if (balance > 1 && value > node.Left.Value)
        {
            node.Left = LeftRotate(node.Left);
            return RightRotate(node);
        }

        if (balance < -1 && value < node.Right.Value)
        {
            node.Right = RightRotate(node.Right);
            return LeftRotate(node);
        }

        return node;
    }

    public void PrintInOrder(Node node)
    {
        if (node == null) return;
        
        PrintInOrder(node.Left);
        Console.Write(node.Value + " ");
        PrintInOrder(node.Right);
    }
}
