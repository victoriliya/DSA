// move zeros to the end
// 
// 8 5 0 10 0 20

var arrInput = new int[] { 8, 5, 0, 10, 0, 20 };
var arrInput1 = new int[] { 0, 0, 8, 10, 0, 20 };

Console.WriteLine(string.Join(",", arrInput));

MoveZerosToTheEndEff(arrInput);

Console.WriteLine(string.Join(",", arrInput));

void NonEffMoveZerosToTheEnd(int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] == 0 )
        {
            for (int j = i + 1; j < arrInput.Length; j++)
            {
                if (arr[j] != 0)
                {
                    arr[i] = arr[j];
                    arr[j] = 0;
                }
            }
        }
    }
}

// 8 5 0 10 0 20

void MoveZerosToTheEndEff(int[] arr){

    int nonZeroCount = 0;
    for (int i = 0; i < arr.Length ; i++)
    {
        if (arr[i] != 0)
        {
            int tmp = arr[nonZeroCount];
            arr[nonZeroCount] = arr[i];
            arr[i] = tmp;
            nonZeroCount++;
        }
    }
}

/*void MoveZerosToTheEnd(int[] myArr)
{
	int lastZeroIndex = myArr[0] == 0 ? 0 : - 1;
	for (int i = 0; i < myArr.Length - 1; i++)
	{
		if (myArr[i] == 0 && myArr[i + 1] != 0)
		{
			if (lastZeroIndex < 0)
			{
                myArr[i] = myArr[i + 1];
                myArr[i + 1] = 0;
                lastZeroIndex = i + 1;
            }
            else
			{
                myArr[lastZeroIndex] = myArr[i + 1];
                myArr[i + 1] = 0;
                lastZeroIndex = lastZeroIndex + 1;
            }
        }
    }
}
*/