Account account = new Account();
account.Owner = "Иван";

account.Deposit(1000);
account.Show();

account.Withdraw(300);
account.Show();

account.Withdraw(5000);
account.Show();

account.Deposit(-100);
account.Show();

class Account
{
    public string Owner;
    public int Balance;

    public void Deposit(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть положительной");
            return;
        }
        Balance = Balance + amount;
    }

    public void Withdraw(int amount)
    {
        if (amount > Balance)
        {
            Console.WriteLine("Недостаточно средств");
            return;
        }
        Balance = Balance - amount;
    }

    public void Show()
    {
        Console.WriteLine($"Счёт {Owner}: баланс {Balance} руб");
    }
}
