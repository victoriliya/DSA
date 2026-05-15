// Get the sum of a giving digits
// example: if n = 1234 -> 1+2+3+4 = 10
var res = SumOfDigits(1234);

Console.WriteLine(res);

int SumOfDigits(int n)
{
    if (n < 1)
    {
        return 0;
    }

    //int lastDigit = n - (n / 10);
    int lastDigit = n % 10;
    
    return lastDigit + SumOfDigits(n = n / 10); ;
}
