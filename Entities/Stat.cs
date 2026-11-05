using System;

namespace Wozcs.Entities;


    public enum Stat { Kapital, Omdømme, Ansvarlighed }

    public class StatHandler
    {
        //Reputation based:
        private Wallet wallet = new Wallet();
        //Reputation based:
        private int omdømme = 0;
        private int ansvarlighed = 0;

        public int GetStat(Stat stat)
        {
            switch (stat)
            {
              case Stat.Kapital:      return (int)wallet.GetMoney();
              case Stat.Omdømme:         return omdømme;
              case Stat.Ansvarlighed:        return ansvarlighed;
              default:
                throw new ArgumentException("Ukendt stat: " + stat);
            }
            //Vai: Use case:
            // if (context.GetStat(Stat.Ansvarlighed) < 20) {
            // udløs strejke}
        }

        public void ChangeStat(Stat stat, int amount)
        {
            switch (stat)
            {
              case Stat.Kapital:
                wallet.ChangeMoney((decimal)amount);  
                //Vai: Math.Clamp(x, 0, 100) returnerer x, men aldrig under 0 og aldrig over 100. Det klarer grænserne på én linje.
                break;
              case Stat.Omdømme:
                omdømme = Math.Clamp(omdømme + amount, 0, 100);
                break;
              case Stat.Ansvarlighed:
                ansvarlighed = Math.Clamp(ansvarlighed + amount, 0, 100);
                break;
              //Vai: Use case: 
              //  context.ChangeStat(Stat.ansvarlighed, -10);
              //  context.ChangeStat(Stat.omdømme, 5);
            }
        }
        public void SetStat(Stat stat, int value)
        {
            ChangeStat(stat, value - GetStat(stat));
        }
        //En ekstra hjælpemetode, hvis vi vil trække det præcise decimal-beløb (med øre) direkte ud af StatHandler
           public decimal GetPreciseCapital()
           {
               return wallet.GetMoney();
           }
           
           //En ekstra hjælpemetode til at bruge procent-funktionen fra Wallet
           public void ChangeCapitalPercentage(decimal percentage)
           {
               wallet.ChangeMoneyPercentage(percentage);
           }
    }
