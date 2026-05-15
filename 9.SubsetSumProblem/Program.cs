//SubSetSumProblem(3);

int res = SubSetSumProblem(new int[] { 1, 2, 3 }, 0, 0, 4, 0);
Console.WriteLine(res);
int SubSetSumProblem(int[] n, int curr, int len, int target, int count)
{
	if (len == n.Length)
	{
        if (curr == target)
        {
            count++;
        }
        return count;
	}



    SubSetSumProblem(n, curr, len + 1, target, count);
	SubSetSumProblem(n, n[len] + curr, len + 1, target, count);

	return count;
}

//								[1, 2, 3]
//							S()							S(1)			
//					S()		   S(2)					S(1)		S(1, 2)
//				S()  S(3)	S(2)	S(2, 3)		S(1)    S(3, 1)  S(1, 2) S(1, 2, 3)
//
//
//