using _18.Data;

var manager = new CarManager();

// Display all cars
manager.DisplayAllCars();

// Add a new car
manager.AddCar("Lamborghini", "Aventador", 2024, 450000, "Orange");

// Display all cars again
manager.DisplayAllCars();

// Find a car by brand
var foundCar = manager.FindCarByBrand("Toyota");
if (foundCar != null)
{
    Console.WriteLine($"Found car: {foundCar}");
}

// Find all cars by brand
var allTeslas = manager.FindAllCarsByBrand("Tesla");
Console.WriteLine($"\nFound {allTeslas.Count} Tesla(s):");
foreach (var tesla in allTeslas)
{
    Console.WriteLine($"  - {tesla}");
}

// Total cars count
Console.WriteLine($"\nTotal cars in collection: {manager.GetCarCount()}");
