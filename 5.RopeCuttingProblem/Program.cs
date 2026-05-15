// Given a rope of lenght n in meters, find an efficient to cut the rope giving three lengths a ,b ,c in meters
// input N = 17, A = 10, B = 11, C = 3

int res = RopeCutingProblem(17, 10, 11, 3);
Console.WriteLine(res);

int RopeCutingProblem(int n, int a, int b, int c)
{
    // edge
    if (n == 0)
    {
        return 0;
    }

    if (n < 0)
    { 
        return -1;
    }

    int first = RopeCutingProblem(n - a, a, b, c);
    int second = RopeCutingProblem(n - b, a, b, c);
    int third = RopeCutingProblem(n - c, a, b, c);

    int max = Math.Max(Math.Max(first, second), third);

    if (max < 0)
    {
        return -1;
    }

    return max + 1;
}