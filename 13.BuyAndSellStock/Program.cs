// See https://aka.ms/new-console-template for more information
var res = new int[] { 1, 5, 3, 8, 12 };
int n = res.Length;
var ans = maxProfit(res, 0, n - 1);
Console.WriteLine(ans);

int BuyAndSellStock(int[] arr)
{
    int profit = 0;
    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] > arr[i - 1])
        { 
            profit += arr[i] - arr[i-1];
        }
    }
    return profit;
}


// 1, 5, 3, 8, 12 
int BuyAndSellStockN(int[] arr, int start, int end)
{
    if (end <= start)
    {
        return 0;
    }

    int profit = 0;

    for (int i = start; i <= end; i++)
    {
        for (int j = i + 1; j < end; j++)
        {
            if (arr[j] > arr[i])
            {
                int currProfit = arr[j] - arr[i] +
                    BuyAndSellStockN(arr, start, i - 1) +
                    BuyAndSellStockN(arr, j + 1, end);
                profit += Math.Max(currProfit, profit);
            }
        }
    }

    return profit;
}

int maxProfit(int[] price, int start, int end)
{
    if (end <= start)
        return 0;

    int profit = 0;

    for (int i = start; i <= end; i++)
    {
        for (int j = i + 1; j < end; j++)
        {
            if (price[j] > price[i])
            {
                int curr_profit = price[j] - price[i]
                                  + maxProfit(price, start, i - 1)
                                  + maxProfit(price, j + 1, end);

                profit += Math.Max(profit, curr_profit);
            }
        }
    }

    return profit;
}