// ABC
// 
// A 
// B
// C
// AB
// AC
// BC
// ABC

//                                                ABC
//                      A                           B                           C
//      AB                       A          B               B         C          
// ABC     ACB                        BAC                BCA     CAB      CBA

/*void PrintComb(string inp, string tmp, int i = 0)
{
	if (inp.Length - 1 == 1)
	{
        Console.WriteLine(tmp);
        return;
    }

    for (int i = 0; i < tmp; i++)
    {

    }

    PrintComb(inp, tmp + inp[i], i+1);
    PrintComb(inp, Swap(tmp + inp[i], 1, 2), i+1);
}
*/
//                                          ABC
//                      ""                                               "A"                    
//            ""                "B"                             "A"                AB             
//   ""               C    B             BC              A             AC      AB         ABC             

string str = "ABC";
//PrintSubArray(str, "");

void PrintSubArray(string str, string tmp, int i = 0)
{
    if (str.Length  == i)
    {
        Console.WriteLine(tmp);
        return;
    }

    PrintSubArray(str, tmp, i + 1);
    PrintSubArray(str, tmp + str[i], i + 1);
}

var arr = new int[] { 2, 3, -8, 7, -1, 2, 3};

//                                                                    0
//                                              0                                                       5
//                                 0                        8                           5                           5, 8
//                      0               3          8                 8, 3      5              5,3              5,8          5,8,3
//                      0               3          8                11      5              8             14          16

var res = SumSubArray(arr, 0, 0);
Console.WriteLine(res);
int SumSubArray(int[] arr, int sum, int i = 0)
{
    if (arr.Length == i)
    {
        return sum;
    }

    return Math.Max(SumSubArray(arr, sum, i + 1) , SumSubArray(arr, sum + arr[i], i + 1));
}


var arr1 = new int[] { 2, 3, -8, 7, -1, 2, 3 };
var res1 = SumSubArrayEff(arr1);
Console.WriteLine(res1);

int SumSubArrayNaive(int[] arr)
{
    int res = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        int tmpSum = 0;
        for(int j = i; j < arr.Length; j++)
        {
            tmpSum += arr[j];
            res = Math.Max(tmpSum, res);
        }
    }

    return res;
}

// 5
// 2, 3, -8, 7, -1, 2, 3
// 2, 5,  5, 12, 11, 13, 16

int SumSubArrayEff(int[] arr)
{
    int res = arr[0];
    int preMax = arr[0];
    for (int i = 1; i < arr.Length; i++)
    {
        preMax = Math.Max(preMax + arr[i], arr[i]);
        res = Math.Max(preMax, res);
    }
    return res;
}