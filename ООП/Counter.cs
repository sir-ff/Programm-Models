Counter counter = new Counter();
counter.Increase(5);
counter.Increase(3);
Console.WriteLine(counter.Value);

counter.Reset();
Console.WriteLine(counter.Value);

class Counter
{
    public int Value;

    public void Increase(int step)
    {
        Value = Value + step;
    }

    public void Reset()
    {
        Value = 0;
    }
}
