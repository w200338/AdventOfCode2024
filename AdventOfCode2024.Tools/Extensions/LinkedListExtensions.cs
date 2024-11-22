namespace AdventOfCode2024.Tools.Extensions;

using System.Reflection;

public static class LinkedListExtensions
{
    private static readonly FieldInfo NextField = typeof(LinkedListNode<long>).GetField("next", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo PreviousField = typeof(LinkedListNode<long>).GetField("prev", BindingFlags.Instance | BindingFlags.NonPublic)!;

    /// <summary>
    /// Linked lists are internally a circular linked list, this just ignores the check to make them non-circular
    /// </summary>
    /// <param name="node"></param>
    /// <returns></returns>
    public static LinkedListNode<long> CircularNext(this LinkedListNode<long> node) => 
        (LinkedListNode<long>) NextField.GetValue(node)!;

    /// <summary>
    /// Linked lists are internally a circular linked list, this just ignores the check to make them non-circular
    /// </summary>
    /// <param name="node"></param>
    /// <returns></returns>
    public static LinkedListNode<long> CircularPrevious(this LinkedListNode<long> node) => 
        (LinkedListNode<long>) PreviousField.GetValue(node)!;
}
