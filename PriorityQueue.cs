using System;
using System.Collections.Generic;

public class ApiRequest
{
    public string Endpoint { get; set; }
    public int Priority { get; set; }

    public ApiRequest(string endpoint, int priority)
    {
        Endpoint = endpoint;
        Priority = priority;
    }
}

public class ApiRequestQueue
{
    private List<ApiRequest> heap = new List<ApiRequest>();
    private readonly object lockObj = new object();

    // Inserción concurrente O(log n)
    public void Enqueue(ApiRequest request)
    {
        lock (lockObj) // Implementación thread-safe
        {
            heap.Add(request);
            HeapifyUp(heap.Count - 1);
        }
    }

    // Soporte de procesamiento masivo
    public void EnqueueBatch(IEnumerable<ApiRequest> requests)
    {
        lock (lockObj)
        {
            foreach (var req in requests)
            {
                heap.Add(req);
                HeapifyUp(heap.Count - 1);
            }
        }
    }

    // Extracción en O(log n) a través del Min Heap structure
    public ApiRequest Dequeue()
    {
        lock (lockObj)
        {
            if (heap.Count == 0) return null;

            ApiRequest root = heap[0];
            heap[0] = heap[heap.Count - 1]; // Toma el último
            heap.RemoveAt(heap.Count - 1); // Borra el último O(1)

            if (heap.Count > 0)
                HeapifyDown(0);

            return root;
        }
    }

    private void HeapifyUp(int index)
    {
        int parent = (index - 1) / 2;
        if (index > 0 && heap[index].Priority < heap[parent].Priority)
        {
            Swap(index, parent);
            HeapifyUp(parent);
        }
    }

    private void HeapifyDown(int index)
    {
        int left = 2 * index + 1;
        int right = 2 * index + 2;
        int smallest = index;

        if (left < heap.Count && heap[left].Priority < heap[smallest].Priority)
            smallest = left;

        if (right < heap.Count && heap[right].Priority < heap[smallest].Priority)
            smallest = right;

        if (smallest != index)
        {
            Swap(index, smallest);
            HeapifyDown(smallest); // Optimización recursiva controlada (Limitada a depth log n)
        }
    }

    private void Swap(int a, int b)
    {
        var temp = heap[a];
        heap[a] = heap[b];
        heap[b] = temp;
    }
}
