using System;
using System.Diagnostics;

// Перечисление критериев жадного выбора для удобства и наглядности
enum GreedyMode
{
    ByRatio,  // По удельной стоимости (цена / вес) по убыванию
    ByPrice,  // По максимальной цене по убыванию
    ByWeight  // По минимальному весу по возрастанию
}

class KnapsackProgram
{
    static int n = 22;          // Меняем для замеров: 18, 22, 26
    static int capacity = 100;  // Меняем для задания 6: 100 и 60
    static int[] weights = new int[n];
    static int[] prices = new int[n];

    static void Main()
    {
        int[] seeds = { 11, 22, 33, 44, 55 }; // Серия из 5 фиксированных наборов данных

        Console.WriteLine($"Параметры: n = {n}, capacity = {capacity}");
        Console.WriteLine("зерно; перебор; жадный кг; %; жадный цена; %; жадный вес; %; время перебора, мс; время жадного, мс");

        foreach (int seed in seeds)
        {
            // Инициализируем генератор фиксированным зерном для воспроизводимости данных
            Random rnd = new Random(seed);
            for (int i = 0; i < n; i++)
            {
                weights[i] = rnd.Next(5, 30);
                prices[i] = rnd.Next(50, 500);
            }

            // Замеряем время точного полного перебора
            var swBrute = Stopwatch.StartNew();
            int best = BestBrute(0, capacity);
            swBrute.Stop();

            // Замеряем время работы жадной эвристики (по удельной цене)
            var swGreedy = Stopwatch.StartNew();
            int byRatio = Greedy(GreedyMode.ByRatio);
            swGreedy.Stop();

            // Запускаем два других критерия жадности для сравнения качества
            int byPrice = Greedy(GreedyMode.ByPrice);
            int byWeight = Greedy(GreedyMode.ByWeight);

            // Выводим строку результатов с расчётом процента от оптимума
            Console.WriteLine(
                $"{seed}; {best}; " +
                $"{byRatio}; {Math.Round(100.0 * byRatio / best, 1)}%; " +
                $"{byPrice}; {Math.Round(100.0 * byPrice / best, 1)}%; " +
                $"{byWeight}; {Math.Round(100.0 * byWeight / best, 1)}%; " +
                $"{swBrute.ElapsedMilliseconds}; {swGreedy.Elapsed.TotalMilliseconds:F4}"
            );
        }
    }

    // Точное решение полным перебором: рекурсивное дерево из 2^n веток (взять или пропустить)
    static int BestBrute(int i, int free)
    {
        if (i == n) return 0;

        int skip = BestBrute(i + 1, free);
        int take = 0;
        if (weights[i] <= free)
            take = prices[i] + BestBrute(i + 1, free - weights[i]);

        return take > skip ? take : skip;
    }

    // Жадный алгоритм: сортировка индексов по выбранному критерию и последовательная загрузка
    static int Greedy(GreedyMode mode)
    {
        int[] order = new int[n];
        for (int i = 0; i < n; i++) order[i] = i;

        // Сортировка предметов согласно выбранному правилу жадности
        for (int a = 0; a < n - 1; a++)
        {
            for (int b = a + 1; b < n; b++)
            {
                bool swapNeeded = false;
                if (mode == GreedyMode.ByRatio)
                {
                    double keyB = (double)prices[order[b]] / weights[order[b]];
                    double keyA = (double)prices[order[a]] / weights[order[a]];
                    swapNeeded = keyB > keyA; // Сортируем по убыванию цены за 1 кг
                }
                else if (mode == GreedyMode.ByPrice)
                {
                    swapNeeded = prices[order[b]] > prices[order[a]]; // По убыванию цены
                }
                else if (mode == GreedyMode.ByWeight)
                {
                    swapNeeded = weights[order[b]] < weights[order[a]]; // По возрастанию веса
                }

                if (swapNeeded)
                {
                    int t = order[a];
                    order[a] = order[b];
                    order[b] = t;
                }
            }
        }

        // Набираем предметы в рюкзак в отсортированном порядке, пока хватает места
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
