using CitySimulator.Domain;

var city = new City("SimCity", 1000, 50000, 80);

Console.WriteLine("--- INICIO DE LA SIMULACIÓN ---");

city.Welcome();

while (city.IsBankrupt() == false)
{
    city.NextTurn();
    city.ShowStatus();
}

Console.WriteLine("La ciudad ha quebrado.");
Console.WriteLine("--- FIN DE LA SIMULACIÓN ---");