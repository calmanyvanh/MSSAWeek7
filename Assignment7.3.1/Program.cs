/*
Assignment7.3.1
You are given the root of a binary search tree (BST) and an integer val.

Find the node in the BST that the node's value equals val and return the subtree rooted with that node. 
If such a node does not exist, return null.
*/


public class TreeNode
{
    public int val;

    public TreeNode left;
    public TreeNode right;

    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}

public class Tree
{
    public TreeNode root;
    public Tree()
    {
        root = null;
    }
    public void Insert(int val)
    {
        root = InsertRec(root, val);
    }
    private TreeNode InsertRec(TreeNode node, int val)
    {
        if (node == null)
        {
            return new TreeNode(val);
        }
        if (val < node.val)
        {
            node.left = InsertRec(node.left, val);
        }
        else if (val > node.val)
        {
            node.right = InsertRec(node.right, val);
        }
        return node;
    }
}

public class Solution
{
    public TreeNode SearchBST(TreeNode root, int val)
    {
        while (root != null)
        {
            if (root.val == val)
            {
                return root;
            }
            else if (val < root.val)
            {
                root = root.left;
            }
            else
            {
                root = root.right;
            }
        }

        return null;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        // Example usage:
        Tree tree = new Tree();
        tree.Insert(4);
        tree.Insert(2);
        tree.Insert(7);
        tree.Insert(1);
        tree.Insert(3);
        TreeNode root = tree.root;

        Solution solution = new Solution();
        int valToSearch = 1;
        TreeNode result = solution.SearchBST(root, valToSearch);
        if (result != null)
        {
            Console.WriteLine($"Found node with value: {result.val}");
        }
        else
        {
            Console.WriteLine("Node not found.");
        }
    }
}

