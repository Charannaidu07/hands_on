using System;
using System.Collections;
using System.Collections.Generic;

namespace HandsOn.Algorithms.DataStructures
{
    public class SinglyLinkedListNode<T>
    {
        public T Value { get; set; }
        public SinglyLinkedListNode<T>? Next { get; set; }

        public SinglyLinkedListNode(T value)
        {
            Value = value;
            Next = null;
        }
    }

    /// <summary>
    /// An advanced, generic singly linked list implementation featuring common operations,
    /// in-place reversing, indexer support, and standard IEnumerable interfaces.
    /// </summary>
    public class SinglyLinkedList<T> : IEnumerable<T>
    {
        public SinglyLinkedListNode<T>? Head { get; private set; }
        public int Count { get; private set; }

        public bool IsEmpty => Head == null;

        /// <summary>
        /// Adds a value to the start of the list. O(1) complexity.
        /// </summary>
        public void AddFirst(T value)
        {
            var newNode = new SinglyLinkedListNode<T>(value)
            {
                Next = Head
            };
            Head = newNode;
            Count++;
        }

        /// <summary>
        /// Adds a value to the end of the list. O(N) complexity (without tail pointer).
        /// </summary>
        public void AddLast(T value)
        {
            var newNode = new SinglyLinkedListNode<T>(value);
            if (Head == null)
            {
                Head = newNode;
            }
            else
            {
                var current = Head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            Count++;
        }

        /// <summary>
        /// Inserts a value at the specified 0-based index. O(N) complexity.
        /// </summary>
        public void InsertAt(int index, T value)
        {
            if (index < 0 || index > Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");

            if (index == 0)
            {
                AddFirst(value);
                return;
            }

            var current = Head;
            for (int i = 0; i < index - 1; i++)
            {
                current = current!.Next;
            }

            var newNode = new SinglyLinkedListNode<T>(value)
            {
                Next = current!.Next
            };
            current.Next = newNode;
            Count++;
        }

        /// <summary>
        /// Removes the first occurrence of the specified value. O(N) complexity.
        /// </summary>
        public bool Remove(T value)
        {
            if (Head == null) return false;

            if (EqualityComparer<T>.Default.Equals(Head.Value, value))
            {
                Head = Head.Next;
                Count--;
                return true;
            }

            var current = Head;
            while (current.Next != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Next.Value, value))
                {
                    current.Next = current.Next.Next;
                    Count--;
                    return true;
                }
                current = current.Next;
            }

            return false;
        }

        /// <summary>
        /// Removes the node at the specified 0-based index. O(N) complexity.
        /// </summary>
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");

            if (index == 0)
            {
                Head = Head!.Next;
                Count--;
                return;
            }

            var current = Head;
            for (int i = 0; i < index - 1; i++)
            {
                current = current!.Next;
            }

            current!.Next = current.Next!.Next;
            Count--;
        }

        /// <summary>
        /// Reverses the list in-place using iterative pointer manipulation. O(N) time and O(1) space.
        /// </summary>
        public void Reverse()
        {
            if (Head == null || Head.Next == null) return;

            SinglyLinkedListNode<T>? prev = null;
            var current = Head;
            SinglyLinkedListNode<T>? next;

            while (current != null)
            {
                next = current.Next;
                current.Next = prev;
                prev = current;
                current = next;
            }

            Head = prev;
        }

        /// <summary>
        /// Clears all elements from the list.
        /// </summary>
        public void Clear()
        {
            Head = null;
            Count = 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            var current = Head;
            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
