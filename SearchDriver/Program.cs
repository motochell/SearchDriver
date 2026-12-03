using SearchDriver.Models;
using SearchDriver.Services;
using SearchDriver.Algoritms;


Random random = new Random();
DriverManager manager = new DriverManager(100, 100);

int TotalDriver = 10; 

for (int i = 1; i <= TotalDriver; i++)
{
    Point position;
    do
    {
        position = new Point( random.Next(100),random.Next(100));

    } while (manager.IsPositionOccupied(position));

    manager.AddDriver(i, position);
}


Point order = new Point(random.Next(100),random.Next(100));
List<Driver> drivers = manager.GetAllDrivers().ToList();


Console.WriteLine($"Заказ: X = {order.X}, Y = {order.Y}");
Console.WriteLine();

Console.WriteLine("Все водители:");
foreach (var driver in drivers)
{
    Console.WriteLine($"ID: {driver.Id}, X: {driver.position.X}, Y: {driver.position.Y}");
}

// BruteForce
BruteForce search = new BruteForce();

var result = search.FindNearestDrivers(manager.GetAllDrivers().ToList(), order);
Console.WriteLine("\nBruteForce:");
foreach (var driver in result)
{
    Console.WriteLine($"ID: {driver.Id}, X: {driver.position.X}, Y: {driver.position.Y}");
}


// PriorityQueue
PriorityQueue queueSearch = new PriorityQueue();

var queueResult = queueSearch.FindNearestDrivers(manager.GetAllDrivers().ToList(), order);

Console.WriteLine("\nPriorityQueue:");

foreach (var driver in queueResult)
{
    Console.WriteLine($"ID: {driver.Id}, X: {driver.position.X}, Y: {driver.position.Y}");
}

//PriorityQueue
KDTree kdSearch = new KDTree();

var kdResult = kdSearch.FindNearestDrivers(manager.GetAllDrivers().ToList(), order);

Console.WriteLine("\nKD-Tree:");

foreach (var driver in kdResult)
{
    Console.WriteLine($"ID: {driver.Id}, X: {driver.position.X}, Y: {driver.position.Y}");
}

