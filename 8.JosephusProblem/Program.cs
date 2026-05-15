// Given a number of people n, and a killing term k.
// Find the safe space when n number of people are eliminated based on the kth term

// Input => n = 7, k = 3
// 0 1 2 3 4 5 6 -> 0 1 3 4 5 6 -- first round, 2 which is the 3rd item will be eliminated
// 0 1 3 4 5 6 -> 0 1 4 5 6 -- second round, 3 which is the 3rd item will be eliminated
// 0 1 4 5 6 -> 0 1 5 6 -- third round, 4 which is the 3rd item will be eliminated
// 0 1 5 6 -> 0 1 6 -- fourth round, 5 which is the 3rd item will be eliminated
// 0 1 6 -> 0 1 -- fifth round, 6 which is the 3rd item will be eliminated
// 0 1 -> 1 -- finally 0 is eliminated like the previous case and zero of finally returned

// Output =< 0

Console.WriteLine(Jos( 7,  3));

int Jos(int n, int k)
{
	if (n == 1)
	{
		return 0;
	}

	return (Jos(n - 1, k) + k) % n;
}
//   A    B    C
//   |    |    | -> 
//  from  aux  dest
//  n - 1 -> from dest aux
//      1 -> from aux dest
// n- 1 -> aux  from dest

//
