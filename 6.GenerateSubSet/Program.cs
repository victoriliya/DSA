// Given a string write a code to print its substring using recursion. Subsets can print in any order
// input => "abc"
// output =< 
// ""
// "a"
// "b"
// "c"
// "ab"
// "bc"
// "ac"
// "abc"
/*
GenerateSubString("abc");

void GenerateSubString(string input)
{
    int pow = 1 << input.Length;
    Console.WriteLine(pow);

    for (int i = 0; i < pow; i++)
    {
        for (int j = 0; j < input.Length; j++)
        {
            if ((i & (1 << j)) != 0) {
                Console.Write(input[j]);
            }
        }
        Console.WriteLine();
    }
}*/

GenerateSubString("ABC");

void GenerateSubString(string input, string curr = "", int len = 0)
{
    if (input.Length == len)
    {
        Console.WriteLine(curr);
        return;
    }

    GenerateSubString(input, curr, len + 1);
    GenerateSubString(input, input[len] + curr, len + 1);
}