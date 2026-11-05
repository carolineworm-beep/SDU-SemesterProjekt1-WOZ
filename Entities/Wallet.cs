using System;
namespace Wozcs.Entities;

public class Wallet
{
    private decimal money = 100;

    public decimal GetMoney()
    {
        return money;
    }

    public void ChangeMoney(decimal amount)
    {
        money += amount;
    }

    public void ChangeMoneyPercentage(int percentage)
    {
        money += (money * percentage) / 100;
    }
}