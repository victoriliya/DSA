// -7, 1, 5, 2, -4, 3, 0
// 3, 4, 8 ,-9, 20, 6
var arr = new int[] { 3, 4, 8, -9, 20, 6 };
var res = EquilibriumCuteEff(arr);

Console.WriteLine(res);
bool EquilibriumNaive(int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        int ls = 0;
        int rs = 0;
        for (int j = 0; j < i; j++)
        {
            ls += arr[j];
        }

        for (int k = i + 1; k < arr.Length; k++)
        {
            rs += arr[k];
        }

        if (ls == rs) 
        {
            return true;
        }
    }

    return false;
}

bool EquilibriumEff(int[] arr)
{
    int n = arr.Length;
    int len = n - 1;
    int[] prefixSum = new int[n];
    int[] suffixSum = new int[n];
    prefixSum[0] = arr[0];
    suffixSum[len] = arr[len];
    len--;
    for (int i = 1; i < n; i++)
    {
        prefixSum[i] = prefixSum[i - 1] + arr[i];
        suffixSum[len] = suffixSum[len + 1] + arr[len];
        len--;
    }

    if ((prefixSum[0] == suffixSum[0]) || (prefixSum[n - 1] == suffixSum[ n - 1]))
    {
        return true;
    }

    for (int i = 0; i < n; i++)
    {
        if (suffixSum[i] == prefixSum[i])
        {
            return true;
        }
    }

    return false;
}


// 3, 4, 8 ,-9, 20, 6

// ls 46            rs
// 32 - 3           0 + 6
// 29 - 4           6 + 20
// 25 - 8           26 - 9
// 17 + 9           17 + 8
// 26 - 20          25 + 4
// 6 - 6            29 + 3
//                  32


bool EquilibriumCuteEff(int[] arr)
{
    int n = arr.Length;
    int ls = 0;
    int rs = 0;
    for (int i = 0; i < n; i++)
    {
        ls += arr[i];
    }

    for (int i = 0; i < n; i++)
    {
        ls -= arr[i];
        if (ls == rs) 
        {
            return true;
        }
        rs += arr[i];
    }

    return false;
}