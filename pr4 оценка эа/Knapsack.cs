using System;
using System.Diagnostics;

class Program
{
    static int n = 22;
    static int capacity = 100;
    static int[] seeds = { 11, 22, 33, 44, 55 };
    static int[] weights = new int[n];
    static int[] prices = new int[n];

    static void Main()
    {
        Console.WriteLine($"Параметры: n = {n}, capacity = {capacity}");
        Console.WriteLine("зерно; перебор; жадный кг; %; жадный цена; %; жадный вес; %; время перебора, мс");

        foreach (int seed in seeds)
        {
            Random rnd = new Random(seed);
            for (int i = 0; i < n; i++)
            {
                weights[i] = rnd.Next(5, 30);
                prices[i] = rnd.Next(50, 500);
            }

            var sw = Stopwatch.StartNew();
            int best = BestBrute(0, capacity);
            sw.Stop();

            int byRatio = Greedy(1);
            int byPrice = Greedy(2);
            int byWeight = Greedy(3);

            Console.WriteLine($"{seed}; {best}; " +
                $"{byRatio}; {Math.Round(100.0 * byRatio / best, 1)}%; " +
                $"{byPrice}; {Math.Round(100.0 * byPrice / best, 1)}%; " +
                $"{byWeight}; {Math.Round(100.0 * byWeight / best, 1)}%; " +
                $"{sw.ElapsedMilliseconds}");
        }
    }

    static int BestBrute(int i, int free)
    {
        if (i == n) return 0;
        int skip = BestBrute(i + 1, free);
        int take = 0;
        if (weights[i] <= free)
            take = prices[i] + BestBrute(i + 1, free - weights[i]);
        return take > skip ? take : skip;
    }

    static int Greedy(int mode)
    {
        int[] order = new int[n];
        for (int i = 0; i < n; i++) order[i] = i;

        for (int a = 0; a < n - 1; a++)
        {
            for (int b = a + 1; b < n; b++)
            {
                bool swap = false;
                if (mode == 1)
                {
                    double keyB = (double)prices[order[b]] / weights[order[b]];
                    double keyA = (double)prices[order[a]] / weights[order[a]];
                    if (keyB > keyA) swap = true;
                }
                else if (mode == 2)
                {
                    if (prices[order[b]] > prices[order[a]]) swap = true;
                }
                else if (mode == 3)
                {
                    if (weights[order[b]] < weights[order[a]]) swap = true;
                }

                if (swap)
                {
                    int t = order[a];
                    order[a] = order[b];
                    order[b] = t;
                }
            }
        }

        int total = 0;
        int free = capacity;
        for (int i = 0; i < n && free > 0; i++)
        {
            if (weights[order[i]] <= free)
            {
                total += prices[order[i]];
                free -= weights[order[i]];
            }
        }
        return total;
    }
}
