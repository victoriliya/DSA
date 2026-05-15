// check pelindrom "AMMA"

Console.WriteLine(CheckPelindrome( "AMMA", 0, 3));
Console.WriteLine(CheckPelindrome( "AMA", 0, 2));
Console.WriteLine(CheckPelindrome( "ASMA", 0, 3));
Console.WriteLine(CheckPelindrome( "ASM", 0, 2));

bool CheckPelindrome(string input, int start, int end)
{
    if (start >= end)
    {
        return true;
    }
    if (input[start] != input[end])
    {
        return false;
    }

   return CheckPelindrome(input, start + 1, end - 1);
}