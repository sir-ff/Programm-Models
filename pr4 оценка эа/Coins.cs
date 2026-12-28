using System;

class CoinsProgram
{
    static void Main()
    {
        int[] coins1 = { 1, 3, 4 };
        int target1 = 6;
        RunTest(coins1, target1);

        int[] coins2 = { 1, 4, 5, 7 };
        int target2 = 9;
        RunTest(coins2, target2);
    }

    static void RunTest(int[] coins, int target)
    {
        int greedyRes = GreedyCoins(coins, target);
        int exactRes = ExactCoins(coins, target);
        Console.WriteLine($"Монеты: [{string.Join(", ", coins)}], Сумма: {target} -> Жадный: {greedyRes} монет, Точный: {exactRes} монет");
    }

    static int GreedyCoins(int[] coins, int amount)
    {
        Array.Sort(coins);
        Array.Reverse(coins);
        int count = 0;
        foreach (int coin in coins)
        {
            while (amount >= coin)
            {
                amount -= coin;
                count++;
            }
        }
        return amount == 0 ? count : -1;
    }

    static int ExactCoins(int[] coins, int amount)
    {
        if (amount == 0) return 0;
        if (amount < 0) return 1000000;

        int minCoins = 1000000;
        foreach (int coin in coins)
        {
            int res = ExactCoins(coins, amount - coin);
            if (res + 1 < minCoins)
            {
                minCoins = res + 1;
            }
        }
        return minCoins;
    }
}
