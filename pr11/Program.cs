using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ОПЫТ 1: ПОСТОЯННАЯ ТЕМПЕРАТУРА ВОЗДУХА (60 °C) ===\n");
        int[] stepsConst = { 5, 10, 20 };
        foreach (int n in stepsConst)
        {
            RunExperiment(n, isConstantAir: true);
        }

        Console.WriteLine("=== ОПЫТ 2: ПЛАВНЫЙ НАГРЕВ ВОЗДУХА (20 + 2*t °C) ===\n");
        int[] stepsLinear = { 5, 10 };
        foreach (int n in stepsLinear)
        {
            RunExperiment(n, isConstantAir: false);
        }
    }

    static void RunExperiment(int n, bool isConstantAir)
    {
        const double end = 10.0;
        double h = end / n;
        double tempEuler = 20.0;
        double tempRk = 20.0;

        double? first50Euler = null;
        double? first50Rk = null;

        Console.WriteLine($"--- Прогон при n = {n} (шаг h = {h:F1} мин) ---");
        Console.WriteLine("Время (мин) | Воздух (°C) | Эйлер (°C)  | RK4 (°C)");

        double air0 = Air(0.0, isConstantAir);
        Console.WriteLine($"{0.0,11:F1} | {air0,11:F1} | {tempEuler,11:F4} | {tempRk,11:F4}");

        for (int i = 0; i < n; i++)
        {
            double t = i * h;
            double tNext = (i + 1) * h;

            tempEuler = EulerStep(t, tempEuler, h, isConstantAir);
            tempRk = Rk4Step(t, tempRk, h, isConstantAir);

            if (first50Euler == null && tempEuler >= 50.0)
                first50Euler = tNext;

            if (first50Rk == null && tempRk >= 50.0)
                first50Rk = tNext;

            double airNext = Air(tNext, isConstantAir);
            Console.WriteLine($"{tNext,11:F1} | {airNext,11:F1} | {tempEuler,11:F4} | {tempRk,11:F4}");
        }

        double exact = isConstantAir
            ? 60.0 - 40.0 * Math.Exp(-end / 5.0)
            : 10.0 + 2.0 * end + 10.0 * Math.Exp(-end / 5.0);

        double errorEuler = Math.Abs(tempEuler - exact);
        double errorRk = Math.Abs(tempRk - exact);

        Console.WriteLine($"\nИтоги при t = 10 мин (Точное значение: {exact:F8} °C):");
        Console.WriteLine($"Эйлер : {tempEuler:F8} °C | Ошибка: {errorEuler:F8} °C | Порог 50 °C: {(first50Euler.HasValue ? $"{first50Euler:F1} мин" : "порог не достигнут")}");
        Console.WriteLine($"RK4   : {tempRk:F8} °C | Ошибка: {errorRk:F8} °C | Порог 50 °C: {(first50Rk.HasValue ? $"{first50Rk:F1} мин" : "порог не достигнут")}");

        if (!isConstantAir)
        {
            double airEnd = Air(end, false);
            Console.WriteLine($"Отставание от воздуха (40 °C): Эйлер на {airEnd - tempEuler:F4} °C, RK4 на {airEnd - tempRk:F4} °C");
        }
        Console.WriteLine();
    }

    static double Air(double t, bool isConstantAir)
    {
        return isConstantAir ? 60.0 : 20.0 + 2.0 * t;
    }

    static double Rate(double t, double temp, bool isConstantAir)
    {
        return (Air(t, isConstantAir) - temp) / 5.0;
    }

    static double EulerStep(double t, double temp, double h, bool isConstantAir)
    {
        return temp + h * Rate(t, temp, isConstantAir);
    }

    static double Rk4Step(double t, double temp, double h, bool isConstantAir)
    {
        double k1 = Rate(t, temp, isConstantAir);
        double k2 = Rate(t + h / 2.0, temp + h * k1 / 2.0, isConstantAir);
        double k3 = Rate(t + h / 2.0, temp + h * k2 / 2.0, isConstantAir);
        double k4 = Rate(t + h, temp + h * k3, isConstantAir);

        return temp + h * (k1 + 2.0 * k2 + 2.0 * k3 + k4) / 6.0;
    }
}
