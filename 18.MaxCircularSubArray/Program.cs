// sd
var arr = new int[] { 5, -2, 3, 4};
var res = MaxCircularSubArray(arr);
Console.WriteLine(res);

int MaxCircularSubArray(int[] arr)
{
    int n = arr.Length;
    int max = 0;
    for (int i = 0; i < n; i++)
    {
        int tmpmax = arr[i];
        int tmpsum = arr[i];
        for (int j = 1; j < n; j++) 
        {
            int idx = (i + j) % n;
            tmpsum += arr[idx];
            tmpmax = Math.Max(tmpmax, tmpsum);
        }
        max = Math.Max(max, tmpmax);
    }

    return max;
}

// { 5, -2, 3, 4 }; -> 10 + 2
// {5, 3, 4}

// { 8, -8, 9, -9, 10, -11, 12 } -> 11 + 9 = 20
// 20

// 10, -3, -4, 7, 6, 5, -4, -1 -> 16 + 7

var arr2 = new int[] { 8, -8, 9, -9, 10, -11, 12 };
var res2 = MaxCircularSubArrayEff(arr2);
Console.WriteLine(res2);

int MaxCircularSubArrayEff(int[] arr)
{
    int max = 0;

    int initialMax = MaxSubArray(arr);
    if (initialMax < 0)
    {
        return initialMax;
    }

    int sum = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        sum += arr[i];
        arr[i] = -arr[i];
    }

    var circularMax = sum + MaxSubArray(arr);

    return Math.Max(max, circularMax);

}

int MaxSubArray(int[] arr)
{
    int max = arr[0];
    int sum = arr[0];

    for (int i = 1; i < arr.Length; i++)
    {
        sum = Math.Max(sum + arr[i], arr[i]);
        max = Math.Max(max, sum);
    }

    return max;
}