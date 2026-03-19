using System;
using System.Collections.Generic;

public class Student : IComparable<Student>
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Student(int id, string name)
    {
        Id = id;
        Name = name;
    }


    public int CompareTo(Student other)
    {
        if (other == null) return 1;
        return Id.CompareTo(other.Id);
    }

    public override string ToString()
    {
        return $"{Id}: {Name}";
    }
}


public class TreeNode
{
    public Student Value;
    public TreeNode Left;
    public TreeNode Right;

    public TreeNode(Student value)
    {
        Value = value;
    }
}


public class StudentBinarySearchTree
{
    public TreeNode Root;

    public void Insert(Student s)
    {
        Root = InsertRecursive(Root, s);
    }

    private TreeNode InsertRecursive(TreeNode node, Student s)
    {
        if (node == null)
            return new TreeNode(s);

        if (s.CompareTo(node.Value) < 0)
            node.Left = InsertRecursive(node.Left, s);
        else
            node.Right = InsertRecursive(node.Right, s);

        return node;
    }


    public void InOrderTraversal(TreeNode node)
    {
        if (node == null) return;
        InOrderTraversal(node.Left);
        Console.WriteLine(node.Value);
        InOrderTraversal(node.Right);
    }
}

public class Program
{
    public static void Main()
    {

        Stack<Student> stack = new Stack<Student>();
        stack.Push(new Student(3, "Ivan"));
        stack.Push(new Student(1, "Petr"));
        stack.Push(new Student(4, "Olga"));
        stack.Push(new Student(2, "Anna"));


        StudentBinarySearchTree bst = new StudentBinarySearchTree();

        while (stack.Count > 0)
        {
            Student s = stack.Pop();
            bst.Insert(s);
        }


        Console.WriteLine("Студенты в бинарном дереве (по возрастанию Id):");
        bst.InOrderTraversal(bst.Root);
    }
}