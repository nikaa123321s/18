namespace _18.Data;

public class CarManager
{
    private List<Car> cars = new();

    public CarManager()
    {
        InitializeDefaultCars();
    }

    /// <summary>
    /// Initialize with default cars from the provided data
    /// </summary>
    private void InitializeDefaultCars()
    {
        cars.Add(new Car("Toyota", "Corolla", 2022, 25000, "White"));
        cars.Add(new Car("BMW", "M5", 2023, 105000, "Black"));
        cars.Add(new Car("Mercedes", "E300", 2021, 55000, "Silver"));
        cars.Add(new Car("Audi", "A6", 2022, 60000, "Gray"));
        cars.Add(new Car("Ford", "Mustang", 2020, 38000, "Red"));
        cars.Add(new Car("Honda", "Civic", 2021, 23000, "Blue"));
        cars.Add(new Car("Hyundai", "Elantra", 2023, 22000, "FluidMetal"));
        cars.Add(new Car("Porsche", "911", 2024, 120000, "Yellow"));
        cars.Add(new Car("Tesla", "Model3", 2023, 40000, "White"));
        cars.Add(new Car("Nissan", "GT-R", 2022, 115000, "MidnightPurple"));
    }

    /// <summary>
    /// Add a new car to the collection
    /// </summary>
    public void AddCar(string brand, string model, int year, decimal price, string color)
    {
        var car = new Car(brand, model, year, price, color);
        cars.Add(car);
        Console.WriteLine($"Car added: {car}");
    }

    /// <summary>
    /// Add an existing Car object to the collection
    /// </summary>
    public void AddCar(Car car)
    {
        cars.Add(car);
        Console.WriteLine($"Car added: {car}");
    }

    /// <summary>
    /// Display all cars in the collection
    /// </summary>
    public void DisplayAllCars()
    {
        if (cars.Count == 0)
        {
            Console.WriteLine("No cars in the collection.");
            return;
        }

        Console.WriteLine("\n=== All Cars ===");
        for (int i = 0; i < cars.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {cars[i]}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Find a car by brand name
    /// </summary>
    public Car? FindCarByBrand(string brand)
    {
        return cars.FirstOrDefault(c => c.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Find all cars by brand name
    /// </summary>
    public List<Car> FindAllCarsByBrand(string brand)
    {
        return cars.Where(c => c.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    /// <summary>
    /// Find a car by model name
    /// </summary>
    public Car? FindCarByModel(string model)
    {
        return cars.FirstOrDefault(c => c.Model.Equals(model, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Get the total number of cars
    /// </summary>
    public int GetCarCount()
    {
        return cars.Count;
    }
}
