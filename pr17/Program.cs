using System;

Rental bike = new Rental();
Console.WriteLine("Задание 1");
Console.WriteLine(bike.Cost(3));
Console.WriteLine(bike.Cost(0));
Console.WriteLine(bike.Cost(-2));
Console.WriteLine(bike.Cost(1));

Console.WriteLine("\nЗадание 2");
Console.WriteLine(bike.Cost(3, true));
Console.WriteLine(bike.Cost(3, false));
Console.WriteLine(bike.Cost(0, true));
Console.WriteLine(bike.Cost(2, true));

Console.WriteLine("\nЗадание 3");
Rental electric = new ElectricRental();
Console.WriteLine(electric.Cost(3));
Console.WriteLine(electric.Cost(3, true));
Console.WriteLine(electric.Cost(-1));
Console.WriteLine(electric.Cost(-1, true));

Console.WriteLine("\nСравнение тарифов");
Rental[] tariffs = { new Rental(), new ElectricRental(), new ChildRental() };
int[] testHours = { -1, 0, 1, 3 };

Console.WriteLine($"{"Часы",5} {"Обычный",10} {"Со шлемом",12} {"Электро",10} {"Со шлемом",12} {"Детский",10} {"Со шлемом",12}");
foreach (int hours in testHours)
{
    Console.Write($"{hours,5}");
    foreach (Rental tariff in tariffs)
    {
        Console.Write($"{tariff.Cost(hours),10} {tariff.Cost(hours, true),12}");
    }
    Console.WriteLine();
}

Console.WriteLine("\nЗадание 4");
Receipt firstReceipt = new Receipt(bike.Cost(3, true));
Receipt secondReceipt = new Receipt(electric.Cost(1));
Receipt totalReceipt = firstReceipt + secondReceipt;

Console.WriteLine($"Первый чек     {firstReceipt.Amount}");
Console.WriteLine($"Второй чек     {secondReceipt.Amount}");
Console.WriteLine($"Общая сумма    {totalReceipt.Amount}");

public class Rental
{
    public virtual int Cost(int hours)
    {
        if (hours <= 0)
        {
            return 0;
        }
        return hours * 120;
    }

    public int Cost(int hours, bool helmet)
    {
        if (hours <= 0)
        {
            return 0;
        }
        int baseCost = Cost(hours);
        return helmet ? baseCost + 50 : baseCost;
    }
}

public class ElectricRental : Rental
{
    public override int Cost(int hours)
    {
        if (hours <= 0)
        {
            return 0;
        }
        return base.Cost(hours) + (hours * 40);
    }
}

public class ChildRental : Rental
{
    public override int Cost(int hours)
    {
        if (hours <= 0)
        {
            return 0;
        }
        return 90 + (hours - 1) * 60;
    }
}

public class Receipt
{
    public int Amount { get; }

    public Receipt(int amount)
    {
        Amount = amount;
    }

    public static Receipt operator +(Receipt a, Receipt b)
    {
        return new Receipt(a.Amount + b.Amount);
    }
}
