
TOH(3, 'A', 'B', 'C');

void TOH(int n, char a, char b, char c)
{
    if (n == 1)
    {
        Console.WriteLine(a + " -> " + c);
        return;
    }

    TOH(n - 1, a, c, b);
    TOH(1, a, b, c);
    TOH(n - 1, b, a, c);
}



Console.WriteLine(Hanoi(3));
Console.WriteLine(Hanoi(2));
int Hanoi(int disks)
{
    return TOHI(disks, 'a', 'b', 'c', 0);
}

int TOHI(int disks, char a, char b, char c, int result)
{
    if (disks == 1)
    {
        Console.WriteLine(a + " -> " + c);
        return 1;
    }
    return TOHI(disks - 1, a, c, b, result) +
    TOHI(1, a, b, c, result) +
    TOHI(disks - 1, b, a, c, result);
     
}