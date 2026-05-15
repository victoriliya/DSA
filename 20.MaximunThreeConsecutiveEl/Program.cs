
using System.ComponentModel.DataAnnotations;

var arr = new int[] { 1, 8, 30, -5, 20, 7 };
//var arr = new int[] { 5, -10, 6, 90, 2 };
var res = MaxThreeElEff(arr, 3);
Console.WriteLine(res);

int MaxThreeEl(int[] arr, int n)
{
	if (arr.Length < 3)
	{
		return -1;
	}
	int max = 0;
	int m = arr.Length - n;
	for (int i = 0; i <= m; i++)
	{
		int tmp = 0;
		for (int j = i; j < i + n; j++)
		{
			tmp += arr[j];
		}
        max = Math.Max(tmp, max);
	}
	return max;
}

// 5, -10, 6, 90, 2;
// 1 -5 + 90
// 86 10 2
// 98
int MaxThreeElEff(int[] arr, int n)
{
	int max = 0;
	int tmp = 0;
	for (int i = 0; i < n; i++)
	{
        tmp += arr[i];
	}

	max = tmp;
	for (int i = 0; i < arr.Length - n; i++)
	{
		tmp = (tmp - arr[i] + arr[i + n]);
        max = Math.Max(max, tmp);
	}

	return max;
}