// rotate an array by 1
//  1, 2, 3, 4, 5  -> 3, 4, 5, 1, 2




void RotateAnArrByN(int[] arr, int n)
{
    while (n > 0)
    {
        Rotate(arr);
        n--;
    }
}

void Rotate(int[] arr){

    int n = arr.Length;
    int tmp = arr[0];
    for (int i = 1; i < n; i++)
    {
        arr[i - 1] = arr[i];
    }

    arr[n - 1] = tmp;
}

var myArr = new int[] { 1, 2, 3, 4, 5 };
Console.WriteLine(string.Join(", ", myArr));
RotateAnArrByNEff(myArr, 2);
Console.WriteLine(string.Join(", ", myArr));

void RotateAnArrByNEff(int[] arr, int n)
{
    int len = arr.Length - 1;
    Reverse(arr, 0, n - 1);
    Reverse(arr, n, len);
    Reverse(arr, 0, len);
}

void Reverse(int[] arr, int start, int end)
{
    while (end > start)
    {
        int tmp = arr[start];
        arr[start] = arr[end];
        arr[end] = tmp;
        start++;
        end--;
    } 
}