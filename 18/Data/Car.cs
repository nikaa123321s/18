namespace _18.Data;

public class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public decimal Price { get; set; }
    public string Color { get; set; }

    public Car(string brand, string model, int year, decimal price, string color)
    {
        Brand = brand;
        Model = model;
        Year = year;
        Price = price;
        Color = color;
    }

    public override string ToString()
    {
        return $"{Brand} {Model} ({Year}) - ${Price} - {Color}";
    }
}
