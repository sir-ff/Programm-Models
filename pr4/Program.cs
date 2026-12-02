using System;
using System.Diagnostics;

int n = 22;         // меняйте: 18, 22, 26
int capacity = 100; // вместимость рюкзака: 100 или 60
int[] seeds = { 11, 22, 33, 44, 55 };
int[] weights = new int[n];
int[] prices = new int[n];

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

    int byRatio = Greedy(0);   // 0 - по цене за килограмм
    int byPrice = Greedy(1);   // 1 - по максимальной цене
    int byWeight = Greedy(2);  // 2 - по минимальному весу

    Console.WriteLine(seed + "; " + best + "; "
        + byRatio + "; " + Math.Round(100.0 * byRatio / best, 1) + "%; "
        + byPrice + "; " + Math.Round(100.0 * byPrice / best, 1) + "%; "
        + byWeight + "; " + Math.Round(100.0 * byWeight / best, 1) + "%; "
        + sw.ElapsedMilliseconds);
}

// точное решение: для каждого предмета две ветки — взять или пропустить
int BestBrute(int i, int free)
{
    if (i == n) return 0;
    int skip = BestBrute(i + 1, free);
    int take = 0;
    if (weights[i] <= free)
        take = prices[i] + BestBrute(i + 1, free - weights[i]);
    return take > skip ? take : skip;
}

// жадный: сортируем по выбранному критерию и берём, пока влезает
// mode: 0 = цена/вес (убыв.), 1 = цена (убыв.), 2 = вес (возр.)
int Greedy(int mode)
{
    int[] order = new int[n];
    for (int i = 0; i < n; i++) order[i] = i;

    for (int a = 0; a < n - 1; a++)
    {
        for (int b = a + 1; b < n; b++)
        {
            bool swap = false;
            if (mode == 0)
            {
                double keyB = (double)prices[order[b]] / weights[order[b]];
                double keyA = (double)prices[order[a]] / weights[order[a]];
                swap = keyB > keyA;
            }
            else if (mode == 1)
            {
                swap = prices[order[b]] > prices[order[a]];
            }
            else if (mode == 2)
            {
                swap = weights[order[b]] < weights[order[a]];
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
