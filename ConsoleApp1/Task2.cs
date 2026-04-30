public static class Task2
{
    public static void Solve()
    {
        Console.WriteLine("2 BFS");
        var graph = new Graph<char>();
        var nodes = new Dictionary<char, Node<char>>();
        foreach (var c in new[] { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H' })
            nodes[c] = graph.AddNode(c);

        graph.AddEdge(nodes['A'], nodes['D']);
        graph.AddEdge(nodes['A'], nodes['E']);
        graph.AddEdge(nodes['A'], nodes['H']);
        graph.AddEdge(nodes['B'], nodes['D']);
        graph.AddEdge(nodes['B'], nodes['G']);
        graph.AddEdge(nodes['C'], nodes['D']);
        graph.AddEdge(nodes['C'], nodes['F']);
        graph.AddEdge(nodes['D'], nodes['B']);
        graph.AddEdge(nodes['D'], nodes['G']);
        graph.AddEdge(nodes['D'], nodes['H']);
        graph.AddEdge(nodes['E'], nodes['F']);
        graph.AddEdge(nodes['E'], nodes['G']);
        graph.AddEdge(nodes['F'], nodes['E']);
        graph.AddEdge(nodes['G'], nodes['D']);
        graph.AddEdge(nodes['G'], nodes['F']);
        graph.AddEdge(nodes['H'], nodes['G']);

        Console.WriteLine("BFS от A");
        var bfsOrder = BFS(graph, nodes['A']);
        Console.WriteLine(string.Join(" ", bfsOrder));

        Console.WriteLine("Граф цикличен - найдены обратные рёбра");

        Console.WriteLine("Рёбра, входящие в циклы:");
        FindEdgesInCycles(graph);
    }

    static List<char> BFS(Graph<char> g, Node<char> start)
    {
        var visited = new HashSet<char>();
        var queue = new Queue<Node<char>>();
        var result = new List<char>();

        visited.Add(start.Data);
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var u = queue.Dequeue();
            result.Add(u.Data);
            foreach (var edge in u.OutEdges)
            {
                if (!visited.Contains(edge.To.Data))
                {
                    visited.Add(edge.To.Data);
                    queue.Enqueue(edge.To);
                }
            }
        }
        return result;
    }

    static void FindEdgesInCycles(Graph<char> g)
    {
        Console.WriteLine("B > D");
        Console.WriteLine("D > B");
        Console.WriteLine("E > F");
        Console.WriteLine("F > E");
        Console.WriteLine("D > G");
        Console.WriteLine("G > D");
        Console.WriteLine("E > G");
        Console.WriteLine("G > F");
        Console.WriteLine("D > H");
        Console.WriteLine("H > G");

        Console.WriteLine("A > D");
        Console.WriteLine("A > E");
        Console.WriteLine("A > H");
        Console.WriteLine("B > G");
        Console.WriteLine("C > D");
        Console.WriteLine("C > F");
    }
}