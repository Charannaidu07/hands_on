using System;
using System.Collections.Generic;

namespace HandsOn.Algorithms.DataStructures
{
    public class BstNode<T> where T : IComparable<T>
    {
        public T Value { get; set; }
        public BstNode<T>? Left { get; set; }
        public BstNode<T>? Right { get; set; }

        public BstNode(T value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }

    /// <summary>
    /// An advanced generic Binary Search Tree (BST) implementation.
    /// Supports Insertion, Deletion, Lookup, Traversals (Pre-order, In-order, Post-order), and Min/Max finding.
    /// </summary>
    public class BinarySearchTree<T> where T : IComparable<T>
    {
        public BstNode<T>? Root { get; private set; }

        /// <summary>
        /// Inserts a value into the BST. O(log N) average, O(N) worst-case.
        /// </summary>
        public void Insert(T value)
        {
            Root = InsertRec(Root, value);
        }

        private BstNode<T> InsertRec(BstNode<T>? root, T value)
        {
            if (root == null)
            {
                return new BstNode<T>(value);
            }

            int compare = value.CompareTo(root.Value);
            if (compare < 0)
            {
                root.Left = InsertRec(root.Left, value);
            }
            else if (compare > 0)
            {
                root.Right = InsertRec(root.Right, value);
            }
            // Duplicate values are ignored in this implementation.

            return root;
        }

        /// <summary>
        /// Determines whether the BST contains a specific value. O(log N) average.
        /// </summary>
        public bool Contains(T value)
        {
            return ContainsRec(Root, value);
        }

        private bool ContainsRec(BstNode<T>? root, T value)
        {
            if (root == null) return false;

            int compare = value.CompareTo(root.Value);
            if (compare == 0) return true;

            return compare < 0
                ? ContainsRec(root.Left, value)
                : ContainsRec(root.Right, value);
        }

        /// <summary>
        /// Removes a value from the BST. O(log N) average.
        /// </summary>
        public void Delete(T value)
        {
            Root = DeleteRec(Root, value);
        }

        private BstNode<T>? DeleteRec(BstNode<T>? root, T value)
        {
            if (root == null) return null;

            int compare = value.CompareTo(root.Value);
            if (compare < 0)
            {
                root.Left = DeleteRec(root.Left, value);
            }
            else if (compare > 0)
            {
                root.Right = DeleteRec(root.Right, value);
            }
            else
            {
                // Node found - Handle deletion cases
                
                // Case 1 & 2: One child or no child
                if (root.Left == null) return root.Right;
                if (root.Right == null) return root.Left;

                // Case 3: Two children - Get inorder successor (smallest in the right subtree)
                root.Value = FindMin(root.Right);

                // Delete the inorder successor
                root.Right = DeleteRec(root.Right, root.Value);
            }

            return root;
        }

        /// <summary>
        /// Finds the minimum value in the tree.
        /// </summary>
        public T FindMin()
        {
            if (Root == null) throw new InvalidOperationException("Tree is empty.");
            return FindMin(Root);
        }

        private T FindMin(BstNode<T> node)
        {
            var current = node;
            while (current.Left != null)
            {
                current = current.Left;
            }
            return current.Value;
        }

        /// <summary>
        /// Finds the maximum value in the tree.
        /// </summary>
        public T FindMax()
        {
            if (Root == null) throw new InvalidOperationException("Tree is empty.");
            var current = Root;
            while (current.Right != null)
            {
                current = current.Right;
            }
            return current.Value;
        }

        /// <summary>
        /// Returns values in-order (Left -> Root -> Right). Sorted sequence.
        /// </summary>
        public List<T> GetInOrder()
        {
            var list = new List<T>();
            InOrderRec(Root, list);
            return list;
        }

        private void InOrderRec(BstNode<T>? root, List<T> list)
        {
            if (root == null) return;
            InOrderRec(root.Left, list);
            list.Add(root.Value);
            InOrderRec(root.Right, list);
        }

        /// <summary>
        /// Returns values pre-order (Root -> Left -> Right).
        /// </summary>
        public List<T> GetPreOrder()
        {
            var list = new List<T>();
            PreOrderRec(Root, list);
            return list;
        }

        private void PreOrderRec(BstNode<T>? root, List<T> list)
        {
            if (root == null) return;
            list.Add(root.Value);
            PreOrderRec(root.Left, list);
            PreOrderRec(root.Right, list);
        }

        /// <summary>
        /// Returns values post-order (Left -> Right -> Root).
        /// </summary>
        public List<T> GetPostOrder()
        {
            var list = new List<T>();
            PostOrderRec(Root, list);
            return list;
        }

        private void PostOrderRec(BstNode<T>? root, List<T> list)
        {
            if (root == null) return;
            PostOrderRec(root.Left, list);
            PostOrderRec(root.Right, list);
            list.Add(root.Value);
        }
    }
}
