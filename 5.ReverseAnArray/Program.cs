// [12345] -> [54321]

//var res = new int[] { 1, 2, 3, 4, 5 };
var res = new int[] {  2, 3, 5 };
Console.WriteLine(string.Join(",", res));
Reverse(res);
Console.WriteLine(string.Join(",", res));

void Reverse(int[] myArr) 
{
    int start = 0;
    int end = myArr.Length - 1;

    while(start < end)
    {
        int tmp = myArr[start];
        myArr[start] = myArr[end];
        myArr[end] = tmp;
        start++;
        end--;
    }

}
