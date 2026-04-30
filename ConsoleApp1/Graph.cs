using System;
using System.Collections.Generic;
using System.Linq;
public class Node<T>
{
    public T Data { get; set; }
    public List<Edge<T>> OutEdges { get; set; } = new List<Edge<T>>();
    public int Index { get; set; }
}

public class Edge<T>
{
    public Node<T> From { get; set; }
    public Node<T> To { get; set; }
    public int Weight { get; set; }
}

public class Graph<T>
{
    public List<Node<T>> Nodes { get; set; } = new List<Node<T>>();
    private bool _isDirected;
    private bool _isWeighted;

    // Конструктор по умолчанию (ориентированный, невзвешенный)
    public Graph() : this(true, false) { }

    // Полный конструктор
    public Graph(bool isDirected, bool isWeighted)
    {
        _isDirected = isDirected;
        _isWeighted = isWeighted;
    }

    public Node<T> AddNode(T data)
    {
        var node = new Node<T> { Data = data, Index = Nodes.Count };
        Nodes.Add(node);
        return node;
    }

    public void AddEdge(Node<T> from, Node<T> to, int weight = 0)
    {
        from.OutEdges.Add(new Edge<T> { From = from, To = to, Weight = weight });
        if (!_isDirected)
        {
            to.OutEdges.Add(new Edge<T> { From = to, To = from, Weight = weight });
        }
    }
}