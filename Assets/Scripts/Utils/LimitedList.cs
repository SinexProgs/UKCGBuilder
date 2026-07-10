using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LimitedList<T>
{
    public T[] List;
    public int Count { get; private set; }
    public int LastElement { get; private set; }
    public int Capacity { get; private set; }
    public int Start { get; private set; }

    public LimitedList(int capacity)
    {
        Capacity = capacity;
        List = new T[capacity];
    }

    public void Add(T item)
    {
        List[LastElement] = item;
        if (Count < Capacity)
            Count++;
        LastElement = (LastElement + 1) % Capacity;
        if (LastElement == Start)
        {
            Start = (Start + 1) % Capacity;
        }
    }
    public T GetLast()
    {
        return List[mod(LastElement - 1, Capacity)];
    }
    public void RemoveLast()
    {
        if (IsEmpty) return;
        //List[LastElement] = default;
        LastElement = mod(LastElement - 1, Capacity);
        List[LastElement] = default;
        if (IsEmpty) { Start = 0; LastElement = 0; }
    }
    public T RemoveAndReturnLast()
    {
        if (IsEmpty) return default;
        //List[LastElement] = default;
        LastElement = mod(LastElement - 1, Capacity);
        T last = List[LastElement];
        List[LastElement] = default;
        if (IsEmpty) { Start = 0; LastElement = 0; }
        return last;
    }

    public void RemoveAll()
    {
        Start = 0;
        LastElement = 0;
    }

    int mod(int x, int m)
    {
        return (x % m + m) % m;
    }


    public bool IsEmpty
    {
        get { return LastElement == Start; }
    }

    public bool IsFull
    {
        get { return (LastElement + 1) % Capacity == Start; }
    }
}
