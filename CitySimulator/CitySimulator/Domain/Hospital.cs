using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace CitySimulator.Domain
{
    internal class Hospital : Building
    {
        public int HealthImpact { get; set; }
        public Hospital(string name, double cost, int happinessImpact, int populationImpact, int healthImpact) : base(name, cost, happinessImpact, populationImpact)
        {
            HealthImpact = healthImpact;
        }

        public override void ApplyEffects(City city)
        {
            base.ApplyEffects(city);
            Console.WriteLine($"El hospital ha mejorado la salud de la ciudad en {HealthImpact} puntos.");
            city.Happiness += (int)0.01 * HealthImpact;
            Console.WriteLine($"La felicidad aumentó en {0.01 * HealthImpact} puntos.");
            Console.WriteLine($"La felicidad actual es de {city.Happiness}");
        }
    }
}
