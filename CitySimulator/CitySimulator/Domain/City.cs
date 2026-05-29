using System;
using System.Collections.Generic;
using System.Text;


namespace CitySimulator.Domain
{
    public class City
    {
        public string Name { get; set; }
        public int Population { get; set; }
        public double Money { get; set; }
        public int Happiness { get; set; }
        public int shift { get; set; }
        public List<Building> Buildings { get; set; } = new List<Building>();

        public City(string name, int population, double money, int happiness)
        {
            Name = name;
            Population = population;
            Money = money;
            Happiness = happiness;
            shift = 0;
        }

        //Creo el metodo para dar la bienvenida a la ciudad
        public void Welcome()
        {
            Console.WriteLine($"Bienvenido a {Name}!");
            Console.WriteLine($"Población inicial: {Population} habitantes.");
            Console.WriteLine($"Dinero inicial: {Money} monedas.");
            Console.WriteLine($"Felicidad inicial: {Happiness}.");
            Console.WriteLine("Presiona una tecla para comenzar...");
            Console.ReadKey();
        }

        //Creo el metodo de mostrar el estado de la ciudad
        public void ShowStatus()
        {
            Console.WriteLine($"Descripción del turno {shift}");
            Console.WriteLine($"Ciudad: {Name}");
            Console.WriteLine($"La población actual es de {Population} habitantes.");
            Console.WriteLine($"El dinero disponible es de {Money} monedas.");
            Console.WriteLine($"La felicidad de los ciudadanos es de {Happiness}.");
            Console.WriteLine($"Número de edificios construidos: {Buildings.Count}\n\n");
            Console.WriteLine("Presiona una tecla para avanzar al siguiente turno...");
            Console.ReadKey();
        }

        //Creo el metodo de construir edificios
        public void Build(Building building)
        {
            if (Money >= building.Cost)
            {
                Money -= building.Cost;
                Buildings.Add(building);
                Population += building.PopulationImpact;
                Happiness += building.HappinessImpact;
                Console.WriteLine($"Se ha construido {building.Name}.");
            }
            else
            {
                Console.WriteLine("No hay suficiente dinero para construir este edificio.");
            }
        }

        //Creo eventos
        List < Event > Events = new List<Event>
        {
            new Event("Pandemia", "Una pandemia que afecta a la población y reduce la felicidad.", -20, -5000, -100),
            new Event("Crisis Económica", "Una crisis económica que reduce el dinero disponible y la felicidad.", -30, -100000, -50),
            new Event("Descubrimiento de Recursos", "Se descubren nuevos recursos naturales que aumentan el dinero y la población.", 10, 2000, 200)
        };

        //Avanzo al siguiente turno
        public void NextTurn()
        {
            Console.WriteLine($"Turno número {shift}");
            //Aumento en 1 el turno
            shift++;

            //Simulación de cambios en la ciudad

            Money += Population * 10;// Aumenta el dinero en 10 por habitante antes de que la población crezca
            Population += (int)(0.02 * Population); // Aumenta la población en un 2%
            Happiness -= 5; // Disminuye la felicidad

            //Aplico los efectos de los edificios
            foreach (Building b in Buildings)
            {
                b.ApplyEffects(this);
            }

            //Realizo una construccion aleatoria
            Random rand = new Random();
            int buildingChance = rand.Next(1, 101);
            if (buildingChance > 90)
            {
                int buildingIndex = rand.Next(0, 3); // Asumiendo que hay al menos 3 tipos de edificios
                switch (buildingIndex)
                {
                    case 0:
                        {
                            Build(new House("Casa1", 3000, 30, 5, 10));
                            break;
                        }
                    case 1:
                        {
                            Build(new Hospital("Hospital1", 10000, 50, 10, 20));
                            break;
                        }
                    case 2:
                        {
                            Build(new Factory("Fábrica1", 15000, 100, 20, 6000));
                            break;
                        }
                }
            }

            //Lanzo un evento aleatorio
            int probability = rand.Next(1, 101);
            if (probability >= 30)
            {
                int eventIndex = rand.Next(0, Events.Count);
                Events[eventIndex].ApplyEffects(this);
            }
        }
        

        //Metodo de bancarrota
        public bool IsBankrupt()
        {
            if (Money <= 0 || Happiness <= 0 || Population <= 0)
            {
                return true;
            }
            return false;
        }
    }
}
