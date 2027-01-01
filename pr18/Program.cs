IItem[] order =
{
    new Bike(3),
    new ElectricBike(2),
    new Helmet()
};

int total = 0;

foreach (IItem item in order)
{
    int price = item.Price();
    Console.WriteLine($"{item.Title} — {price} руб.");
    total += price;
}

Console.WriteLine($"Итого — {total} руб.");

int totalRefund = 0;

foreach (IItem item in order)
{
    if (item is IReturnable rent)
    {
        int refund = rent.Refund();
        Console.WriteLine($"Возврат за {item.Title} — {refund} руб.");
        totalRefund += refund;
    }
}

Console.WriteLine($"Всего к возврату — {totalRefund} руб.");
Console.WriteLine($"Остаётся к оплате — {total - totalRefund} руб.");

interface IItem
{
    string Title { get; }
    int Price();
}

interface IReturnable : IItem
{
    int Refund();
}

class Helmet : IItem
{
    public string Title => "Шлем";
    public int Price() => 50;
}

class Bike : IReturnable
{
    protected readonly int hours;

    public Bike(int duration)
    {
        hours = duration;
    }

    public virtual string Title => "Велосипед";

    public virtual int Price() => hours * 120;

    public int Refund()
    {
        int fullPrice = Price();
        int firstHourPrice = fullPrice / hours;
        return fullPrice - firstHourPrice;
    }
}

class ElectricBike : Bike
{
    public ElectricBike(int duration) : base(duration)
    {
    }

    public override string Title => "Электровелосипед";

    public override int Price() => base.Price() + hours * 40;
}
// смотрю креоса и делаю дз ляпота :)