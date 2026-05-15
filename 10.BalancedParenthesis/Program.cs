// See https://aka.ms/new-console-template for more information
Console.WriteLine(new char[] { 'c', 'h', 'a', 'r' });

char[] arr = new char[4];

BalancedParenthesis(arr, 2, 0, 0, 0);


void BalancedParenthesis(char[] arr, int n, int i, int o, int c)
{
    if (i == arr.Length)
    {
        Console.WriteLine(arr);
    }

    if (o < n)
    {
        arr[i] = '(';
        BalancedParenthesis(arr, n, i + 1, o + 1, c);
    }

    if (c < o)
    {
        arr[i] = ')';
        BalancedParenthesis(arr, n, i + 1, o, c + 1);
    }

}