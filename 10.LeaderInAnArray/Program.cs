// 
var arr = new int[] { 7, 10, 4, 7, 3, 5, 2};
LeadersInAnArray(arr);
void LeadersInAnArray(int[] myArr)
{
    int n = myArr.Length - 1;
    int currentLeader = myArr[n];
    Console.WriteLine(currentLeader);
    for (int i = n - 1; i > 0; i--)
    {
        if (myArr[i] > currentLeader)
        {
            currentLeader = myArr[i];
            Console.WriteLine(currentLeader);
        }
    }
}