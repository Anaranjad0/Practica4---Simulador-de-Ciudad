using System;
using System.Collections.Generic;
using System.Text;

namespace CitySimulator.Domain
{
    internal class Factory : Building
    {
        public double MoneyProfit { get; set; }
        public Factory(string name, double cost, int happinessImpact, int populationImpact, double moneyProfit) : base(name, cost, happinessImpact, populationImpact)
        {
            moneyProfit = MoneyProfit;
        }

        public override void ApplyEffects(City city)
        {
            base.ApplyEffects(city);
            Console.WriteLine($"La fábrica ha generado {MoneyProfit} monedas de beneficio.");
            city.Money += MoneyProfit;
            Console.WriteLine($"El dinero de la ciudad ahora es: {city.Money}");
        }
    }
}
