using System;
using System.Collections.Generic;
using System.Text;

namespace CitySimulator.Domain
{
    internal class House : Building
    {
        public int Capacity { get; set; }
        public House(string name, double cost, int happinessImpact, int populationImpact, int capacity) : base(name, cost, happinessImpact, populationImpact)
        {
            Capacity = capacity;
        }


    }
}
