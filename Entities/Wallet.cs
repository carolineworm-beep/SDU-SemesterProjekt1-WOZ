using System;

namespace Wozcs.Entities;

public class Wallet
{
    // Starter på 100 kr./dollars. 'm' fortæller C# det er en decimal.
    private decimal money = 100m;

    public decimal GetMoney()
    {
        return money;
    }

    public void ChangeMoney(decimal amount)
    {
        money += amount;
    }

    public void ChangeMoneyPercentage(decimal percentage)
    {
        money += (money * percentage) / 100m;
    }
}