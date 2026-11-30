using UnityEngine;

public class QuickSort : Sorter
{
    public override Entity[] Sort(Entity[] input) {
        int low = 0;
        int high = input.Length - 1;

        subSort(input, low, high);

        return input;
    }

    private void subSort(Entity[] input, int low, int high) {
        if(low >= high || low < 0) {
            return;
        }

        int partitionIndex = Partition(input, low, high);

        subSort(input, low, partitionIndex - 1);
        subSort(input, partitionIndex + 1, high);
    }

    private int Partition(Entity[] input, int low, int high) {
        Entity pivot = input[high];

        int i = low - 1;

        for (int j = low; j < high; j++) {
            if (input[j].SortValue < pivot.SortValue) {
                i++;

                Entity loopTemp = input[j];
                input[j] = input[i];
                input[i] = loopTemp;
            }
        }

        Entity temp = input[i + 1];
        input[i + 1] = input[high];
        input[high] = temp;

        return i + 1;
    }
}
