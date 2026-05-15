// See https://aka.ms/new-console-template for more information
var arr = new int[] { 2, 3, 10, 6, 4, 8, 1 };
var res = MaximumDifferenceProblemWIthOrderEff(arr);
Console.WriteLine(res);

int MaximumDifferenceProblemWIthOrderNaive(int[] arr)
{
	if (arr.Length == 1)
	{
		return arr[0];
    }

    int max = arr[1] - arr[0];
	for (int i = 0; i < arr.Length; i++) 
	{
		for (int j = i; j < arr.Length; j++) {
			int sum = arr[j] - arr[i];
            max = Math.Max(max, sum);
        }
	}

	return max;
}

// var arr = new int[] { 2, 3, 10, 6, 4, 8, 1 };

int MaximumDifferenceProblemWIthOrderEff(int[] arr)
{
    if (arr.Length == 1)
    {
        return arr[0];
    }

    int max = arr[1] - arr[0];
    int min = arr[0];
    for (int i = 1; i < arr.Length; i++)
    {
        max = Math.Max(max, arr[i] - min);
        min = Math.Min(min, arr[i]);
    }

    return max;
}