public class TreeNode
{
    public char Val;
    public TreeNode Left, Right;
    public TreeNode(char val) { Val = val; }
}

public static class Task4
{
    public static void Solve()
    {
        Console.WriteLine("Задание 4 Обходы дерева");


        TreeNode root = new TreeNode('A');
        root.Left = new TreeNode('B');
        root.Right = new TreeNode('C');
        root.Left.Left = new TreeNode('D');
        root.Left.Left.Left = new TreeNode('G');
        root.Left.Left.Right = new TreeNode('H');
        root.Right.Left = new TreeNode('E');
        root.Right.Right = new TreeNode('F');
        root.Right.Right.Right = new TreeNode('I');

        Console.Write("Прямой (Preorder): ");
        PreOrder(root);
        Console.WriteLine();

        Console.Write("Симметричный (Inorder): ");
        InOrder(root);
        Console.WriteLine();

        Console.Write("Обратный (Postorder): ");
        PostOrder(root);
        Console.WriteLine();
    }

    static void PreOrder(TreeNode n)
    {
        if (n == null) return;
        Console.Write(n.Val + " ");
        PreOrder(n.Left);
        PreOrder(n.Right);
    }
    static void InOrder(TreeNode n)
    {
        if (n == null) return;
        InOrder(n.Left);
        Console.Write(n.Val + " ");
        InOrder(n.Right);
    }
    static void PostOrder(TreeNode n)
    {
        if (n == null) return;
        PostOrder(n.Left);
        PostOrder(n.Right);
        Console.Write(n.Val + " ");
    }
}