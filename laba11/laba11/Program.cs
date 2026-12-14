
Console.Write("Введите название алмаза: ");
string name = Console.ReadLine()!;
Console.Write("Введите вес (в каратах): ");
double weight = double.Parse(Console.ReadLine()!);
Console.Write("Введите качество огранки (в баллах): ");
int quality = int.Parse(Console.ReadLine()!);
Diamond diamond = new Diamond(name, weight, quality);
Console.WriteLine(diamond);

Console.Write("Введите название алмаза: ");
name = Console.ReadLine()!;
Console.Write("Введите вес (в каратах): ");
weight = double.Parse(Console.ReadLine()!);
Console.Write("Введите качество огранки (в баллах): ");
quality = int.Parse(Console.ReadLine()!);
Console.Write("Введите цвет (белый, голубой, зеленый и т.п.): ");
string color = Console.ReadLine()!;
DiamondWithColor diamondWithColor = new DiamondWithColor(name, weight, quality, color);
Console.WriteLine(diamondWithColor);

class Diamond
{
    public string? Name { get; set; }

    private double weight;
    public double Weight
    {
        get { return weight; }
        set
        {
            if (value >= 0) weight = value;
        }
    }

    private int cutQuality;
    public int CutQuality
    {
        get { return cutQuality; }
        set
        {
            if (value >= 0) cutQuality = value;
        }
    }

    public Diamond(string name, double _weight, int _cutQuality)
    {
        Name = name;
        Weight = _weight;
        CutQuality = _cutQuality;
    }

    protected virtual double Q()
    {
        return 0.4 * Weight + 0.6 * CutQuality;
    }

    public override string? ToString()
    {
        return $"Название: {Name}, вес: {Weight} карат, " +
            $"качество огранки: {CutQuality} баллов, Q = {Q():F2}";
    }
}

class DiamondWithColor : Diamond
{
    public string? Color { get; set; }

    public DiamondWithColor(string name, double _weight,
        int _cutQuality, string color) :
        base(name, _weight, _cutQuality)
    {
        Color = color;
    }

    protected override double Q()
    {
        if (Color == "голубой")
            return base.Q() + 1;
        else if (Color == "зеленый")
            return base.Q() - 0.5;
        else
            return base.Q();
    }

    public override string? ToString()
    {
        return $"Название: {Name}, вес: {Weight} карат, " +
            $"качество огранки: {CutQuality} баллов, цвет: {Color}, " +
            $"Qp = {Q():F2}";
    }
}