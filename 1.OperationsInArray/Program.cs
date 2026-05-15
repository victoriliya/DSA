// insert into an array 
// 1, 2, 3, 5, 0, 0 -> 1, 4, 2, 3, 5, 0

//var res = insertIntoArray(new int[] { 1, 2, 3, 5, 0, 0 },  4,  2);
//Console.WriteLine(res);
int insertIntoArray(int[] myArr, int item, int idx)
{
	if (myArr.Length < idx || idx < 0)
	{
		return -1;
	}

	idx--;
	int n = myArr.Length - 1;

    for (int i = n - 1; i >= idx; i--)
	{
		myArr[i + 1] = myArr[i];
    }
	myArr[idx] = item;


    return 1;
}


// delete from an array 
// 1, 2, 3, 5, 0, 0 -> 1 = 135000
/*var arr = new int[] { 1, 2, 3, 5, 0, 0 };
Console.WriteLine(string.Join(", ", arr));
var res1 = deleteFromArray(arr,  2);
int deleteFromArray(int[] myArr, int idx)
{
    if (myArr.Length < idx || idx < 0)
    {
        return -1;
    }

    idx--;
    int n = myArr.Length;
    bool flag = false;
    for (int i = 0; i < n; i++)
    {
        if (i >= idx && i < n - 1)
        {
            myArr[i] = myArr[i + 1];
            flag = true;
        }

        if (flag == true && i == n)
        {
            myArr[i] = 0;
        }
    }

    return 1;
}

Console.WriteLine(string.Join(", ", arr));*/
var arr = new int[] { 1, 2, 3, 5, 7, 9 };
Console.WriteLine(string.Join(", ", arr));
var res1 = deleteFromArray2(arr, 7);
int deleteFromArray2(int[] myArr, int item)
{
    int i = 0;
    for (i = 0; i < myArr.Length; i++)
    {
        if (myArr[i] ==  item)
        {
            break;
        }
    }

    int n = arr.Length - 1;
    for (int j = i; j < n; j++)
    {
        myArr[j] = myArr[j + 1];
    }

    /*    
    int n = arr.Length;
    for (int j = i; j < n; j++)
    {
        myArr[j] = myArr[j + 1];
    }*/

    return 1;
}

Console.WriteLine(string.Join(", ", arr));
