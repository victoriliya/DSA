// 0, 1, 0, 2, 1, 0, 1, 3, 2, 1, 2, 1

//var arr = new int[] { 0, 1, 0, 2, 1, 0, 1, 3, 2, 1, 2, 1 };
var arr = new int[] { 4, 2, 0, 3, 2, 5 };

var trap = Trap(arr);

Console.WriteLine(trap);

int TrappingRainProblem(int[] arr)
{
    int high1 = 0;
    int high2 = 0;
    int low = 0;

    int res = 0;

    for (int i = 0; i < arr.Length - 1; i++)
    {
        if (arr[i] > arr[i + 1])
        {
            high1 = arr[i];
            int count = 0;
            for (int j = i + 1; j < arr.Length; j++)
            {
                if (count > 0 && arr[i] <= arr[j])
                {
                    high2 = arr[j];
                    high1 -= low;
                    high2 -= low;
                    int t = high1 == high2 ? high1 : Math.Abs(high1 - high2);
                    res = res + t * count;

                    break;
                }
                else
                {
                    count++;
                    low = Math.Max(low, arr[j]);
                }
            }
            count = 0;
            low = 0;
        }

    }

    return res;
}


int Trap(int[] arr)
{
    int res = 0;
    for (int i = 1; i < arr.Length - 1; i++)
    {
        int lb = arr[i];
        for (int j = 0; j < i; j++)
        {
            if (arr[j] > lb )
            {
                lb = arr[j];
            }
        }

        int rb = arr[i];
        for (int j = i + 1; j < arr.Length; j++)
        {
            if (arr[j] > lb)
            {
                rb = arr[j];
            }
        }

        int sh = Math.Min(lb, rb);

        res += sh - arr[i];
    }

    return res;
}