using System;
using UnityEngine;

public class Heap<T> where T : IHeapItem<T>
{
    private T[] items;
    public int Count { get; private set; }

    public Heap(int maxHeapSize)
    {
        items = new T[maxHeapSize];
        Count = 0;
    }

    public void Add(T item)
    {
        item.HeapIndex = Count;
        items[Count] = item;
        SortUp(item);
        Count++;
    }

    public T RemoveFirst()
    {
        if (Count == 0)
            throw new InvalidOperationException("Heap is empty!");

        T firstItem = items[0];
        Count--;
        T lastItem = items[Count];
        
        items[0] = lastItem;
        lastItem.HeapIndex = 0;

        if (Count > 0)
            SortDown(lastItem);

        return firstItem;
    }

    public void UpdateItem(T item)
    {
        SortUp(item); // For min-heap, only need to sort up (cost may have decreased)
        // Optionally: SortDown(item) if cost can increase — but usually we just re-add in A*
    }

    public bool Contains(T item)
    {
        if (item.HeapIndex < 0 || item.HeapIndex >= Count)
            return false;
        return Equals(items[item.HeapIndex], item);
    }

    public void Clear()
    {
        Count = 0;
    }

    private void SortUp(T item)
    {
        int parentIndex = (item.HeapIndex - 1) / 2;

        while (true)
        {
            T parent = items[parentIndex];
            if (item.CompareTo(parent) < 0) // Lower value = higher priority (min-heap)
            {
                Swap(item, parent);
                parentIndex = (item.HeapIndex - 1) / 2;
            }
            else
            {
                break;
            }

            if (item.HeapIndex == 0)
                break;
        }
    }

    private void SortDown(T item)
    {
        while (true)
        {
            int leftChildIndex = item.HeapIndex * 2 + 1;
            int rightChildIndex = item.HeapIndex * 2 + 2;
            int smallestIndex = item.HeapIndex;

            if (leftChildIndex < Count && items[leftChildIndex].CompareTo(items[smallestIndex]) < 0)
            {
                smallestIndex = leftChildIndex;
            }

            if (rightChildIndex < Count && items[rightChildIndex].CompareTo(items[smallestIndex]) < 0)
            {
                smallestIndex = rightChildIndex;
            }

            if (smallestIndex == item.HeapIndex)
                break;

            Swap(item, items[smallestIndex]);
        }
    }

    private void Swap(T a, T b)
    {
        items[a.HeapIndex] = b;
        items[b.HeapIndex] = a;
        
        int tempIndex = a.HeapIndex;
        a.HeapIndex = b.HeapIndex;
        b.HeapIndex = tempIndex;
    }
}

public interface IHeapItem<T> : IComparable<T>
{
    int HeapIndex { get; set; }
}