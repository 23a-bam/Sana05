
namespace Task1;

public class Motorcycle : Vehicle
{
    public int EngineVolume { get; private set; }
    public bool HasWindshield { get; private set; }

    public Motorcycle(string brand, string model, int year, decimal price,
        int engineVolume, bool hasWindshield)
        : base(brand, model, year, price)
    {
        EngineVolume = engineVolume;
        HasWindshield = hasWindshield;
    }

    public Motorcycle(Motorcycle moto)
    {
        Brand = moto.Brand;
        Model = moto.Model;
        Year = moto.Year;
        Price = moto.Price;
        EngineVolume = moto.EngineVolume;
        HasWindshield = moto.HasWindshield;
    }

    public override string DisplayInfo()
    {
        string s = string.Format(
            $"Мотоцикл: {Brand} {Model} {Year}\nЦіна: {Price:F2} грн\n" +
            $"Об'єм двигуна: {EngineVolume} см^3\n{HasWindshieldInfo()}\n" +
            $"Максимальна швидкість: {GetMaxSpeed()} км/год\nТранспортний податок: {CalculateTax():F2} грн\n");
        Console.Write(s);
        return s;
    }

    private string HasWindshieldInfo()
    {
        return HasWindshield ? "Наявне вітрове скло" : "Відсутнє вітрове скло";
    }

    public override decimal CalculateTax()
    {
        return Price * 0.008m + EngineVolume * 0.5m;
    }

    public override int GetMaxSpeed()
    {
        return 200;
    }
}