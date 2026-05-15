// 10, 12, 14, 7, 8
//var arr = new int[] { 10, 12, 14, 7, 8 };
var arr = new int[] { 7, 10, 13, 14 };
//var arr = new int[] { 10, 12, 8 };
Console.WriteLine(LongestEvenOddSubArrayKraden(arr));

int LongestEvenOddSubArray(int[] arr)
{
    int max = 1;
    bool flag1 = IsEven(arr[0]);

    int tmp = 1;
    for (int i = 1; i < arr.Length; i++)
    {
        var t = IsEven(arr[i]);
        if (t == !flag1)
        {
            tmp++;
        }
        else
        {
            tmp = 1;
        }
        flag1 = t;

        max = Math.Max(tmp, max);
    }

    return max;
}

bool IsEven(int n)
{
    return n % 2 == 0;
}

int LongestEvenOddSubArrayKraden(int[] arr)
{
    int max = 1;
    int tmp = 1;
    for (int i = 1; i < arr.Length; i++)
    {
        if ((IsEven(arr[i]) && !IsEven(arr[i - 1])) || (!IsEven(arr[i]) && IsEven(arr[i - 1])))
        {
            tmp++;
            max = Math.Max(tmp, max);
        }
        else
        {
            tmp = 1;
        }

    }

    return max;
}
