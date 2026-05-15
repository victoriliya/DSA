// Rotate an array by 1
// 1 2 3 4 5 
var intArr = new int[] { 1, 2, 3, 4, 5 };
Console.WriteLine(string.Join(",", intArr));
RotateAnArrayByOne(intArr);
Console.WriteLine(string.Join(",", intArr));
void RotateAnArrayByOne(int[] arr)
{
	for (int i = 0; i < arr.Length - 1; i++)
	{
		int tmp = arr[i];
		arr[i] = arr[i + 1];
		arr[i + 1] = tmp;
	}
}

var intArr2 = new int[] { 1, 2, 3, 4, 5 };

RotateAnArrayByOneerCount(intArr2);
Console.WriteLine(string.Join(",", intArr2));
void RotateAnArrayByOneerCount(int[] arr)
{
    for (int i = arr.Length - 1; i > 0; i--)
    {
        int tmp = arr[i];
        arr[i] = arr[i - 1];
        arr[i - 1] = tmp;
    }
}
