using System;
using System.Collections.Generic;
using System.Text;

namespace CitySimulator.Domain
{
    public abstract class Building
    {
        public string Name { get; set; }
        public double Cost { get; set; }
        public int HappinessImpact { get; set; }
        public int PopulationImpact { get; set; }

        public Building(string name, double cost, int happinessImpact, int populationImpact)
        {
            Name = name;
            Cost = cost;
            HappinessImpact = happinessImpact;
            PopulationImpact = populationImpact;
        }

        public virtual void ApplyEffects(City city)
        {
            city.Happiness += HappinessImpact;
            city.Population += PopulationImpact;
        }

    }
}
