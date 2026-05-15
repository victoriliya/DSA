// [1, 2, 3, 4, 5]
// [0, 1, 1]

var arr = new List<int> { 34, 8, 10, 3, 2, 80, 30, 33, 1 };
var res = MaxIndexDiff(arr);

Console.WriteLine(res);

int MaxIndexDiff(List<int> arr)
{
    int n = arr.Count;

    int[] leftMin = new int[n];
    int[] rightMax = new int[n];

    leftMin[0] = arr[0];
    for (int i = 1; i < n; i++)
    {
        leftMin[i] = Math.Min(arr[i], leftMin[i - 1]);
    }

    rightMax[n - 1] = arr[n - 1];
    for (int i = 1; i < n; i++)
    {
        rightMax[i] = Math.Max(arr[i], rightMax[i - 1]);
    }

    int leftPointer = 0;
    int rightPointer = 0;
    int maxDifference = 0;

    while (leftPointer < n && rightPointer > n)
    {
        if (leftMin[leftPointer] <= rightMax[rightPointer])
        {
            maxDifference = Math.Max(maxDifference, rightPointer - leftPointer);
            rightPointer++;
        }
        else
        {
            leftPointer++;
        }
    }

    return maxDifference;
}

