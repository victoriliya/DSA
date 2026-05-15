// remove duplicates from a sorted array

//var res = RemoveDup(new int[] { 1, 1, 2, 2, 2, 3, 4, 4 });
//Console.WriteLine(string.Join(",", res));

int[] RemoveDup(int[] myArr)
{
    int[] tmpArr = new int[myArr.Length];

	tmpArr[0] = myArr[0];

	int currTmpInx = 0;
    for (int i = 1; i < myArr.Length; i++)
	{
		if (myArr[i] > tmpArr[currTmpInx])
		{
			currTmpInx++;
            tmpArr[currTmpInx] = myArr[i];
        }
	}

	return tmpArr;
}


var res1 = RemoveDupEff(new int[] { 1, 1, 2, 2, 2, 3, 4, 4 });
Console.WriteLine(string.Join(",", res1));

int[] RemoveDupEff(int[] myArr)
{
	int tmp = myArr[0];
	int currIdx = 1;
	for (int i = 1; i < myArr.Length; i++) 
	{
		if (myArr[i] > tmp)
		{
            tmp = myArr[i];
			myArr[currIdx] = myArr[i];
            myArr[i] = 0;
            currIdx++;
        }
        else
		{
			myArr[i] = 0;
        }
	}

	return myArr;
}