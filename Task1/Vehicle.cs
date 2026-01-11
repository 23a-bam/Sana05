namespace Task1;

public class Vehicle
{
    public string Brand { get; protected set; }
    public string Model { get; protected set; }
    public int Year { get; protected set; }
    public decimal Price { get; protected set; }

    public Vehicle()
    {
        Brand = "";
        Model = "";
        Year = 1970;
        Price = 0;
    }

    public Vehicle(string brand, string model, int year, decimal price)
    {
        Brand = brand;
        Model = model;
        Year = year;
        Price = price;
    }

    public Vehicle(Vehicle vehicle)
    {
        Brand = vehicle.Brand;
        Model = vehicle.Model;
        Year = vehicle.Year;
        Price = vehicle.Price;
    }

    public virtual string DisplayInfo()
    {
        string s = string.Format(
            $"Транспортний засіб: {Brand} {Model} {Year}\nЦіна: {Price:F2} грн\n" + 
            $"Максимальна швидкість: {GetMaxSpeed()} км/год\nТранспортний податок: {CalculateTax():F2} грн\n");
        Console.Write(s);
        return s;
    }

    public virtual decimal CalculateTax()
    {
        return Price * 0.01m;
    }

    public virtual int GetMaxSpeed()
    {
        return 100;
    }
}