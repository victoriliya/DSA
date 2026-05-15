// Get the second largest element in an array

var res = SecondLargestElementInAnArrayLinear(new int[] { 5, 20, 12, 20, 8 });
Console.WriteLine(res);

int LargestElementInAnArray(int[] myArr)
{
    if (myArr.Length == 0)
    {
        return -1;
    }
    int largest = 0;

    for (int i = 1; i < myArr.Length; i++)
    {
        largest = myArr[largest] < myArr[i] ? i : largest;
    }

    return largest;
}


int SecondLargestElementInAnArray(int[] myArr)
{
    int largest = LargestElementInAnArray(myArr);

    int secondLargets = -1;
    for (int i = 0; i < myArr.Length; i++) {
        if (myArr[largest] != myArr[i])
        {
            if (secondLargets == -1)
            {
                secondLargets = i;
            }
            else if (myArr[i] > myArr[secondLargets])
            {
                secondLargets = i;
            }
        }
    }

    return secondLargets;
}

int SecondLargestElementInAnArrayLinear(int[] myArr)
{
    int largest = 0;
    int secondLarget = -1;

    for (int i = 1; i < myArr.Length; i++)
    {
        if (myArr[i] > myArr[largest])
        {
            secondLarget = largest;
            largest = i;
        }else if (myArr[i] != myArr[largest])
        {
            if (myArr[i] > myArr[secondLarget])
            {
                secondLarget = i;
            }
        }
    }

    return secondLarget;
}
