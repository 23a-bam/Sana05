namespace Task1;

public class Truck : Vehicle
{
    public double LoadCapacity { get; protected set; }
    public int NumberOfAxles { get; protected set; }

    public Truck(string brand, string model, int year, decimal price, double loadCapacity, int axles)
        : base(brand, model, year, price)
    {
        LoadCapacity = loadCapacity;
        NumberOfAxles = axles;
    }

    public Truck(Truck truck)
    {
        Brand = truck.Brand;
        Model = truck.Model;
        Year = truck.Year;
        Price = truck.Price;
        LoadCapacity = truck.LoadCapacity;
        NumberOfAxles = truck.NumberOfAxles;
    }

    public override string DisplayInfo()
    {
        string s = string.Format(
            $"Вантажівка: {Brand} {Model} {Year}\nЦіна: {Price:F2} грн\n" +
            $"Вантажопідйомність: {LoadCapacity} т\nКількість осей: {NumberOfAxles}\n" +
            $"Максимальна швидкість: {GetMaxSpeed()} км/год\nТранспортний податок: {CalculateTax():F2} грн\n");
        Console.Write(s);
        return s;
    }

    public override decimal CalculateTax()
    {
        return Price * 0.02m + (decimal)(LoadCapacity * 1000);
    }

    public override int GetMaxSpeed()
    {
        return 120;
    }
}