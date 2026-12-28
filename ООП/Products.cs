Product tea = new Product();
tea.Name = "Чай";
tea.Price = 180;
tea.Stock = 25;

Product coffee = new Product();
coffee.Name = "Кофе";
coffee.Price = 450;

tea.Show();
coffee.Show();

class Product
{
    public string Name;
    public int Price;
    public int Stock;

    public void Show()
    {
        Console.WriteLine($"{Name}: {Price} руб, на складе {Stock} шт");
    }
}
