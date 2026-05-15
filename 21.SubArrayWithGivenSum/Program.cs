//
var arr = new int[] { 1, 4, 20, 3, 10, 5 };
var res = SubArrayWithGivenSum(arr, 33);
Console.WriteLine(res);

bool SubArrayWithGivenSum(int[] arr, int sum)
{
    int max = arr[0];
    int tmpSum = arr[0];

    for (int i = 1; i < arr.Length; i++)
    {
        tmpSum = Math.Max(tmpSum + arr[i], arr[i]);
        max = Math.Max(tmpSum, max);
        if (tmpSum == sum)
        {
            return true;
        }
    }


    return false;
}


//                                                          ABC
//                               ""                                                 "A"                 
//             ""                         "B"                        "A"                        "AB"
//     ""             "C"          "B"              "BC"       "A"          "AC"        "AB"              "ABC"

SubSets("ABC", "", 0);
void SubSets(string str, string tmp, int idx)
{
    if (str.Length == idx)
    {
        Console.WriteLine(tmp);
        return;
    }

    SubSets(str, tmp, idx + 1);
    SubSets(str, tmp + str[idx], idx + 1);
}