namespace Task1;

public class Car : Vehicle
{
    public int NumberOfDoors { get; protected set; }
    public FuelType FuelType { get; protected set; }

    public Car() { }

    public Car(string brand, string model, int year, decimal price, int doors, FuelType fuelType)
        : base(brand, model, year, price)
    {
        NumberOfDoors = doors;
        FuelType = fuelType;
    }

    public Car(Car car)
    {
        Brand = car.Brand;
        Model = car.Model;
        Year = car.Year;
        Price = car.Price;
        NumberOfDoors = car.NumberOfDoors;
        FuelType = car.FuelType;
    }

    public override string DisplayInfo()
    {
        string s = string.Format(
            $"Легковий автомобіль: {Brand} {Model} {Year}\nЦіна: {Price:F2} грн\n" +
            $"Кількість дверей: {NumberOfDoors}\nТип палива: {FuelType.ToString()}" +
            $"\nМаксимальна швидкість: {GetMaxSpeed()} км/год\nТранспортний податок: {CalculateTax():F2} грн\n");
        Console.Write(s);
        return s;
    }

    public override decimal CalculateTax()
    {
        if (FuelType == FuelType.Electric) return Price * 0.005m;
        else return Price * 0.015m;
    }

    public override int GetMaxSpeed()
    {
        return 180;
    }
}