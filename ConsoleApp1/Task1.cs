public static class Task1
{
    public enum EdgeType { Tree, Forward, Back, Cross }

    public static void Solve()
    {
        Console.WriteLine("Задание 1 DFS");
        var graph = new Graph<char>();
        var nodes = new Dictionary<char, Node<char>>();

      
        foreach (var c in new[] { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H' })
            nodes[c] = graph.AddNode(c);


        graph.AddEdge(nodes['A'], nodes['E']);
        graph.AddEdge(nodes['A'], nodes['F']);
        graph.AddEdge(nodes['B'], nodes['C']);
        graph.AddEdge(nodes['B'], nodes['E']);
        graph.AddEdge(nodes['C'], nodes['B']);
        graph.AddEdge(nodes['C'], nodes['D']);
        graph.AddEdge(nodes['D'], nodes['E']);
        graph.AddEdge(nodes['D'], nodes['H']);
        graph.AddEdge(nodes['E'], nodes['G']);
        graph.AddEdge(nodes['F'], nodes['G']);
        graph.AddEdge(nodes['H'], nodes['G']);

        int time = 0;
        var pre = new int[graph.Nodes.Count];
        var post = new int[graph.Nodes.Count];
        var colors = new int[graph.Nodes.Count]; 

        foreach (var node in graph.Nodes)
        {
            if (colors[node.Index] == 0)
                DFS(graph, node, ref time, pre, post, colors);
        }

        Console.WriteLine("Вершина / Pre / Post");
        foreach (var node in graph.Nodes)
            Console.WriteLine($"   {node.Data}    /  {pre[node.Index]}  /  {post[node.Index]}");

        Console.WriteLine("\nРебра:");
        foreach (var node in graph.Nodes)
        {
            foreach (var edge in node.OutEdges)
            {
                var type = Classify(edge, pre, post, colors);
                Console.WriteLine($"{edge.From.Data} > {edge.To.Data}: {type}");
            }
        }
    }

    static void DFS(Graph<char> g, Node<char> u, ref int time, int[] pre, int[] post, int[] colors)
    {
        colors[u.Index] = 1; 
        pre[u.Index] = ++time;
        foreach (var edge in u.OutEdges)
        {
            if (colors[edge.To.Index] == 0)
                DFS(g, edge.To, ref time, pre, post, colors);
        }
        post[u.Index] = ++time;
        colors[u.Index] = 2; 
    }

    static EdgeType Classify(Edge<char> e, int[] pre, int[] post, int[] colors)
    {

        if (pre[e.From.Index] < pre[e.To.Index] && post[e.From.Index] > post[e.To.Index])
        {

            if (post[e.From.Index] == pre[e.To.Index] + 1)
                return EdgeType.Tree;

            return EdgeType.Forward;
        }
        else if (pre[e.From.Index] > pre[e.To.Index] && post[e.From.Index] < post[e.To.Index])
            return EdgeType.Back;
        else
            return EdgeType.Cross;
    }
}