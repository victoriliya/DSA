// {10, 20, 10, 5, 15}
var arr = new int[] { 10, 20, 10, 5, 15 };
var res = PrefixSum(arr, 0, 2);
Console.WriteLine(res);

int PrefixSum(int[] arr, int i, int j)
{
    int sum = 0;
    int tmpSum = arr[k - 1];
    for (int k = 1; j < arr.Length; k++)
    {
        tmpSum += arr[k]; 
        arr[k] = tmpSum;
    }

    if (i >= 0 && i <= arr.Length && j >= 0 && j <= arr.Length && j >= i)
    {
        return arr[j] - arr[i];
    }

    return sum;
}
