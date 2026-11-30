namespace AlcoholCalculator.Core;

public record Vessel(string Name, double SizeMl);
public record Drink(string Name, double Percent);

public static class Presets
{
    public static readonly Vessel[] Vessels =
    {
        new("Kieliszek 50 ml", 50),
        new("Kieliszek do wina 150 ml", 150),
        new("Szklanka 250 ml", 250),
        new("Kufel 500 ml", 500),
    };

    public static readonly Drink[] Drinks =
    {
        new("Wódka", 40),
        new("Wino", 12),
        new("Piwo", 5),
        new("Whisky", 40),
    };
}