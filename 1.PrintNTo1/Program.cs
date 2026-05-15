// Write a program to print n to 1

PrintNTo1(10);
void PrintNTo1(int n)
{
    Console.WriteLine(n);
    if (n == 1)
    {
        return;
    }
    PrintNTo1(n - 1);
}

Print1ToN(10);
void Print1ToN(int n)
{
    if (n == 0)
    {
        return;
    }
    Print1ToN(n - 1);
    Console.WriteLine(n);
}