// 8,7,6,8,6,6,6,6
var arr = new int[] { 8, 7, 6, 8, 6, 6, 6, 6 };
//var res = MajorityElement(arr);
//Console.WriteLine();
//Console.WriteLine(res);


int MajorityElement(int[] arr)
{
    int flag = arr.Length / 2;
    int n = -1;
    int num = -1;
    for (int i = 0; i < arr.Length; i++)
    {
        int sum = 1;
        for (int j = 1; j < arr.Length; j++)
        {
            int idx = (i + j) % arr.Length;
            if (arr[i] == arr[idx])
            {
                sum++;
            }
        }
        if (sum > n && sum > flag)
        {
            n = Math.Max(n, sum);
            num = arr[i];
        }
        
    }

    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] == num)
        {
            Console.Write(i);
        }
    }

    return n;
}

// 8,7,6,8,6,6,6,6
var arr2 = new int[] { 8, 7, 6, 8, 6, 6, 6, 6 };
var res2 = MajorityElementEff(arr2);

Console.WriteLine();
Console.WriteLine(res2);

int MajorityElementEff(int[] arr)
{
    int count = 1;
    int res = 0;
    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] == arr[i - 1])
        {
            count++;
        }
        else
        {
            count--;
        }

        if (count == 0)
        {
            res = i;
            count = 1;
        }
    }

    count = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] == arr[res])
        {
            count++;
            Console.Write(i);
        }
    }

    if (count < arr.Length)
    {

    }
    return count;
}
