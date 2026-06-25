using System;
using HandsOn.Algorithms.DataStructures;
using HandsOn.Algorithms.Algorithms;

namespace HandsOn.Algorithms
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   DSA Practice Codes Implementation   ");
            Console.WriteLine("========================================\n");

            // 1. Singly Linked List Test
            Console.WriteLine("--- 1. Testing Singly Linked List ---");
            var list = new SinglyLinkedList<int>();
            list.AddLast(10);
            list.AddLast(20);
            list.AddLast(30);
            list.AddFirst(5);
            list.InsertAt(2, 15); // List: 5 -> 10 -> 15 -> 20 -> 30

            Console.WriteLine($"Original List (Count: {list.Count}): {string.Join(" -> ", list)}");
            list.Reverse();
            Console.WriteLine($"Reversed List: {string.Join(" -> ", list)}");
            list.Remove(15);
            Console.WriteLine($"List after removing 15: {string.Join(" -> ", list)}");
            Console.WriteLine();

            // 2. Binary Search Tree Test
            Console.WriteLine("--- 2. Testing Binary Search Tree (BST) ---");
            var bst = new BinarySearchTree<int>();
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(70);
            bst.Insert(20);
            bst.Insert(40);
            bst.Insert(60);
            bst.Insert(80);

            Console.WriteLine($"In-order (Sorted): {string.Join(", ", bst.GetInOrder())}");
            Console.WriteLine($"Pre-order: {string.Join(", ", bst.GetPreOrder())}");
            Console.WriteLine($"Post-order: {string.Join(", ", bst.GetPostOrder())}");
            Console.WriteLine($"Contains 40? {bst.Contains(40)} (Expected True)");
            Console.WriteLine($"Contains 99? {bst.Contains(99)} (Expected False)");
            Console.WriteLine($"Min value: {bst.FindMin()} (Expected 20)");
            Console.WriteLine($"Max value: {bst.FindMax()} (Expected 80)");

            Console.WriteLine("Deleting 30 (node with two children)...");
            bst.Delete(30);
            Console.WriteLine($"In-order after deletion: {string.Join(", ", bst.GetInOrder())}");
            Console.WriteLine();

            // 3. QuickSort & Binary Search Test
            Console.WriteLine("--- 3. Testing QuickSort & Binary Search ---");
            int[] data = { 34, 7, 23, 32, 5, 62, 32, 12, 9, 1 };
            Console.WriteLine($"Original Array: {string.Join(", ", data)}");
            SearchAndSort.QuickSort(data);
            Console.WriteLine($"Sorted Array (QuickSort): {string.Join(", ", data)}");

            int searchTarget = 23;
            int foundIndex = SearchAndSort.BinarySearch(data, searchTarget);
            Console.WriteLine($"Binary Search for {searchTarget}: Index {foundIndex} (Value: {data[foundIndex]})");
            
            searchTarget = 99;
            foundIndex = SearchAndSort.BinarySearch(data, searchTarget);
            Console.WriteLine($"Binary Search for {searchTarget}: Index {foundIndex} (Expected -1)");
            Console.WriteLine();

            Console.WriteLine("========================================");
            Console.WriteLine("           All tests completed          ");
            Console.WriteLine("========================================");
        }
    }
}
