//
var left = new int[] { 1, 2, 3 };
var right = new int[] { 4, 5, 7};

var res = MaxAppearingElementNaive(left, right);
Console.WriteLine(res);

int MaxAppearingElementNaive(int[] left, int[] right)
{
    int max = 0;
    int n = left.Length;
    int[] freq = new int[100];

    for (int i = 0; i < n; i++)
    {
        for (int j = left[i]; j <= right[i]; j++)
        {
            freq[j] += 1;
        }
    }

    int res = 0;
    for (int i = 0; i < 100; i++)
    {
        if (freq[i] > freq[res])
        {
            res = i;
        }
    }

    return res;
}