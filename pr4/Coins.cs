using System;

class CoinsProgram
{
    static void Main()
    {
        // Пример 1: классический случай из теории (номиналы 1, 3, 4; сумма 6)
        int[] coins1 = { 1, 3, 4 };
        int target1 = 6;
        Console.WriteLine($"Монеты: [{string.Join(", ", coins1)}], сумма: {target1} -> " +
                          $"жадный: {GreedyCoins(coins1, target1)} монет, " +
                          $"точный: {ExactCoins(coins1, target1)} монет.");

        // Пример 2: собственный контрпример (номиналы 1, 7, 10; сумма 14)
        // Жадный возьмёт 10 + 1 + 1 + 1 + 1 (5 монет), точный возьмёт 7 + 7 (2 монеты)
        int[] coins2 = { 1, 7, 10 };
        int target2 = 14;
        Console.WriteLine($"Монеты: [{string.Join(", ", coins2)}], сумма: {target2} -> " +
                          $"жадный: {GreedyCoins(coins2, target2)} монет, " +
                          $"точный: {ExactCoins(coins2, target2)} монет.");
    }

    // Жадный алгоритм: на каждом шаге берём самую крупную подходящую монету
    static int GreedyCoins(int[] coins, int amount)
    {
        int[] sorted = (int[])coins.Clone();
        Array.Sort(sorted);
        Array.Reverse(sorted); // Упорядочиваем номиналы от большего к меньшему

        int count = 0;
        int rem = amount;
        foreach (int coin in sorted)
        {
            while (rem >= coin)
            {
                rem -= coin;
                count++;
            }
        }
        return rem == 0 ? count : -1;
    }

    // Точное решение: рекурсивный перебор всех вариантов вычитания монет из остатка
    static int ExactCoins(int[] coins, int amount)
    {
        if (amount == 0) return 0;

        int minCoins = int.MaxValue;
        foreach (int coin in coins)
        {
            if (coin <= amount)
            {
                int res = ExactCoins(coins, amount - coin);
                if (res != int.MaxValue && res + 1 < minCoins)
                    minCoins = res + 1;
            }
        }
        return minCoins;
    }
}
