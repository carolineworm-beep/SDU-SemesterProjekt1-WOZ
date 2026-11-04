using System;

namespace Wozcs.Entities;


    public enum Stat { Shadiness, Morale, Loyalty, Sustainability, Strikechance }

    public class StatHandler
    {
        //Reputation based:
        private int shadiness = 0;
        private int strikechance = 0;
        private int sustainability = 0;
        private int morale = 0;
        private int loyalty = 0;

        public int GetStat(Stat stat)
        {
            switch (stat)
            {
                case Stat.Shadiness:      return shadiness;
                case Stat.Morale:         return morale;
                case Stat.Loyalty:        return loyalty;
                case Stat.Sustainability: return sustainability;
                case Stat.Strikechance:   return strikechance;
                default:
                    throw new ArgumentException("Ukendt stat: " + stat);
            }
            //Use case:
            // if (context.GetStat(Stat.Morale) < 20) {
            // udløs strejke}
        }

        public void ChangeStat(Stat stat, int amount)
        {
            switch (stat)
            {
                case Stat.Shadiness:
                    shadiness = Math.Clamp(shadiness + amount, 0, 100); 
                    //Math.Clamp(x, 0, 100) returnerer x, men aldrig under 0 og aldrig over 100. Det klarer grænserne på én linje.
                    break;
                case Stat.Morale:
                    morale = Math.Clamp(morale + amount, 0, 100);
                    break;
                case Stat.Loyalty:
                    loyalty = Math.Clamp(loyalty + amount, 0, 100);
                    break;
                case Stat.Sustainability:
                    sustainability = Math.Clamp(sustainability + amount, 0, 100);
                    break;
                case Stat.Strikechance:
                    strikechance = Math.Clamp(strikechance + amount, 0, 100);
                    break;
                //Use case: 
                //  context.ChangeStat(Stat.Morale, -10);
                //  context.ChangeStat(Stat.Sustainability, 5);
            }
        }
    }
