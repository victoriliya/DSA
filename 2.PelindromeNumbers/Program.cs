/*
In a realm where numbers hold secrets, a captivating challenge awaits, which is to, Check if the Number is Palindrome !!!

Problem Description: We are given an n-digit number. The task is to find if the number is palindrome or not, provided that, n>=0.

If the Reversed Number is equal to the original number, then the number is said to be a palindrome number, otherwise not

Input: 78987
Output: Yes

Input: 8668
Output: Yes

Input: 8
Output: Yes

Input: 21
Output: No

Input: 837
Output: No
 */

Console.WriteLine(IsPelindrome(242));
Console.WriteLine(IsPelindrome(123));
bool IsPelindrome(int n)
{
    int tmp = n;
    int rev = 0;
    while (n > 0)
    {
        int lastNumber = n % 10;
        rev = rev * 10 + lastNumber;
        n /= 10;
    }

    return tmp == rev;
}