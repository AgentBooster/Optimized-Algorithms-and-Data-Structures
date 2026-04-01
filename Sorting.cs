using System;
using System.Threading.Tasks;

public class Sorting
{
    // Reemplaza BubbleSort (O(n^2)) por QuickSort (O(n log n) y espacio in-situ)
    public static void QuickSort(int[] arr, int left, int right)
    {
        if (left < right)
        {
            int pivotIndex = Partition(arr, left, right);

            // Soporte para ejecución en paralelo (Paralelización) a través de Task
            Parallel.Invoke(
                () => QuickSort(arr, left, pivotIndex - 1),
                () => QuickSort(arr, pivotIndex + 1, right)
            );
        }
    }

    private static int Partition(int[] arr, int left, int right)
    {
        int pivot = arr[right];
        int i = left - 1;

        for (int j = left; j < right; j++)
        {
            if (arr[j] <= pivot)
            {
                i++;
                Swap(arr, i, j);
            }
        }
        Swap(arr, i + 1, right);
        return i + 1;
    }

    private static void Swap(int[] arr, int a, int b)
    {
        int temp = arr[a];
        arr[a] = arr[b];
        arr[b] = temp;
    }

    public static void PrintArray(int[] arr)
    {
        Console.WriteLine(string.Join(" ", arr));
    }
}
