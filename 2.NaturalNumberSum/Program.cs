// return the sun of all natural numbers
// if n = 3 return 3 + 2 + 1 = 6

var res = NaturalNumberSum(3);

Console.WriteLine(res);
int NaturalNumberSum(int n)
{
    if (n == 1)
    {
        return 1;
    }

    return n + NaturalNumberSum(n-1);
}

// 3 + 2 -> 
// 2 + 1 
// 2 + 1 