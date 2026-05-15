// Say you are given unique charater string, print out its permustion
// => ABC = 
// <= ABC  
// => BAC  
// => CBA  
// => BCA  
// => CAB  
// => ACB
// 

//                                              ABC                                                     1
//               ABC                            BAC                             CBA                     2
//        ABC            ACB             BAC          BCA                  CBA       CAB                3


// SWAP


//Console.WriteLine(Swap("ABC", 0, 1));

PrintingAllPermutation("ABC");

string Swap(string strInput, int i, int j)
{
    if (string.IsNullOrEmpty(strInput))
    {
        return string.Empty;
    }
    var input = strInput.ToCharArray();

    (input[i], input[j]) = (input[j], input[i]);

    return new string(input);
}

void PrintingAllPermutation(string input, int i = 0)
{
    if (i == (input.Length - 1))
    {
        Console.WriteLine(input);
        return;
    }

    for (int j = i; j < input.Length; j++) {
        input = Swap(input, i, j);
        PrintingAllPermutation(input, i + 1);
        input = Swap(input, i, j);
    }
}

