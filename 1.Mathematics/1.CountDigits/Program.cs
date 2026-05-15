// See https://aka.ms/new-console-template for more information

/*
 In a realm where numbers hold secrets, a captivating challenge awaits, which is to, Count digits in a number !!!

Problem Description: We are given an n-digit number. The task is to find the number of digits in the number, provided that, n>0.

Examples:

Input: 256
Output: 3

Input: 75
Output: 2

Input: 5
Output: 1
 */


Console.WriteLine(CountDigits(132)); // 3
Console.WriteLine(CountDigits(1)); // 1
Console.WriteLine(CountDigits(564743)); // 6

int CountDigits(int n)
{
    int count = 0;
    while(n != 0)
	{
		count++;
        n /= 10;
	}

	return count;
}


Console.WriteLine(CountDigitsRec(132)); // 3
Console.WriteLine(CountDigitsRec(1)); // 1
Console.WriteLine(CountDigitsRec(564743)); // 6

int CountDigitsRec(int n)
{
	if (n == 0)
	{
		return 1;
	}

	return 1 + CountDigits(n = n / 10);
}
