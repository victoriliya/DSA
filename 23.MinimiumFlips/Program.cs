// 

int MinimiunFlips(int[] arr)
{
    int res = 0;
    int ones = 0;
    int xeros = 0;

    return 0;
}

int[] arr = { 1, 1, 0, 0, 0, 1, 0, 0, 1, 1 };
MinimiunFlipsEff(arr);
void MinimiunFlipsEff(int[] arr)
{
    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] != arr[i - 1])
        {
            if (arr[i] != arr[0])
            {
                Console.Write($"From {i} to ");
            }
            else
            {
                Console.WriteLine($"{i - 1}");

            }
        }
    }

    if (arr[0] != arr[arr.Length - 1])
    {
        Console.WriteLine($"{arr.Length - 1}");
    }
}