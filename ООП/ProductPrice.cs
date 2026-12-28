Product tea = new Product();
tea.Name = "Чай";
tea.Price = 180;
tea.Stock = 25;

tea.SetPrice(-50);
tea.SetPrice(250000);
tea.SetPrice(220);
tea.Show();

class Product
{
    public string Name;
    public int Price;
    public int Stock;

    public void SetPrice(int newPrice)
    {
        if (newPrice <= 0 || newPrice > 100000)
        {
            Console.WriteLine("Цена должна быть от 1 до 100000 руб");
            return;
        }
        Price = newPrice;
    }

    public void Show()
    {
        Console.WriteLine($"{Name}: {Price} руб, на складе {Stock} шт");
    }
}
