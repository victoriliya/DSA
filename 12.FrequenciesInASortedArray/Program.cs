// 

//var arr = new int[] { 10, 10, 10, 3, 3, 3, 4, 4 };
//var arr = new int[] { 10, 10, 10, 3, 3, 3, 4, 4 };
var arr = new int[] { 10 };
FrequenciesInASortedArray(arr);
void FrequenciesInASortedArray(int[] arr)
{
	int tmp = arr[0];
	int count = 1;
	for (int i = 1; i < arr.Length ; i++)
	{
		if (arr[i] != tmp )
		{
            Console.WriteLine(arr[i - 1] + " " + count);
            tmp = arr[i];
            count = 1;
            continue;
        }
        count++;
    }

    Console.WriteLine(arr[arr.Length - 1] + " " + count);
}