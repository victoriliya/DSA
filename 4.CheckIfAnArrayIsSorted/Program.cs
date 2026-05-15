// return true if an array is sorted

/*var res = CheckIfAnArrayIsSorted(new int[] { 2, 3, 4, 5, 5, 3  });

Console.WriteLine(res);*/
bool CheckIfAnArrayIsSorted(int[] myArr)
{
    bool result = true;

    for (int i = 0; i < myArr.Length; i++)
    {
        for (int j = i + 1; j < myArr.Length; j++)
        {
            if (myArr[i] > myArr[j])
            {
                return false;
            }
        }
    }

    return result;
}

var res = CheckIfAnArrayIsSortedEff(new int[] { 2, 3});

Console.WriteLine(res);
bool CheckIfAnArrayIsSortedEff(int[] myArr)
{
    bool result = true;

    for (int i = 0; i < myArr.Length - 1; i++)
    {
        if (myArr[i] > myArr[i+1])
        {
            return false;
        }
    }

    return result;
}