public static class Task3
{
    public static void Solve()
    {
        Console.WriteLine("Задание 3 Дийкстра");



        int[,] matrix = {
            {0, 3, 1, 999, 1, 999, 1},
            {999, 0, 999, 999, 1, 3, 999},
            {999, 2, 0, 4, 999, 2, 999},
            {999, 2, 999, 0, 4, 1, 999},
            {1, 5, 999, 3, 0, 1, 999},
            {999, 4, 2, 3, 999, 0, 1},
            {3, 999, 999, 2, 999, 999, 0}
        };

        var dist = Dijkstra(matrix, 0, 7); 

        string[] labels = { "a", "b", "c", "d", "e", "f", "g" };
        for (int i = 0; i < 7; i++)
        {
            if (i == 0) continue;
            Console.WriteLine($"a > {labels[i]}: {dist[i]}");
        }
    }

    static int[] Dijkstra(int[,] graph, int src, int V)
    {
        int[] dist = new int[V];
        bool[] visited = new bool[V];
        for (int i = 0; i < V; i++) dist[i] = 999;

        dist[src] = 0;

        for (int count = 0; count < V - 1; count++)
        {
            int u = -1;
            int min = 999;
            for (int v = 0; v < V; v++)
                if (!visited[v] && dist[v] <= min) { min = dist[v]; u = v; }

            if (u == -1) break;
            visited[u] = true;

            for (int v = 0; v < V; v++)
                if (!visited[v] && graph[u, v] != 999 && dist[u] + graph[u, v] < dist[v])
                    dist[v] = dist[u] + graph[u, v];
        }
        return dist;
    }
}