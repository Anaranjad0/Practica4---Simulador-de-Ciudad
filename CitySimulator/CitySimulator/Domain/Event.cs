using System;
using System.Collections.Generic;
using System.Text;

namespace CitySimulator.Domain
{
    public class Event
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int HappinessImpact { get; set; }
        public double MoneyImpact { get; set; }
        public int PopulationImpact { get; set; }

        public Event ( string name, string description, int happinessImpact, double moneyImpact, int populationImpact)
        {
            Name = name;
            Description = description;
            HappinessImpact = happinessImpact;
            MoneyImpact = moneyImpact;
            PopulationImpact = populationImpact;
        }

        public void ApplyEffects(City city)
        {
            Console.WriteLine($"Evento: {Name}");
            Console.WriteLine(Description);
            city.Happiness += HappinessImpact;
            city.Money += MoneyImpact;
            city.Population += PopulationImpact;
            Console.WriteLine($"La felicidad ha cambiado en {HappinessImpact} puntos.");
            Console.WriteLine($"El dinero ha cambiado en {MoneyImpact} monedas.");
            Console.WriteLine($"La población ha cambiado en {PopulationImpact} habitantes.");
        }
    }
}
