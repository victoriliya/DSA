// Find the largest element in an array

var res = LargestElementInAnArray(new int[] { 2, 4, 1, 10, 7 });
Console.WriteLine(res);

int LargestElementInAnArray(int[] myArr)
{
    if (myArr.Length == 0)
    {
        return -1;
    }
    int largest = myArr[0];

    for (int i = 1; i < myArr.Length; i++)
    {
        largest = largest < myArr[i] ? myArr[i] : largest;
    }

    return largest;
}