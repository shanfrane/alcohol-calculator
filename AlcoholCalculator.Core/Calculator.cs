namespace AlcoholCalculator.Core;

public record CalculationResult(double DrinkVolumeMl, double PureAlcoholMl);

public static class Calculator
{
    public static CalculationResult Calculate(double vesselSizeMl, double percent, int count)
    {
        if (vesselSizeMl <= 0)
            throw new ArgumentException("Rozmiar statku musi być większy od 0.");
        if (percent < 0 || percent > 100)
            throw new ArgumentException("Wartość procentowa musi mieścić się w przedziale od 0 do 100.");
        if (count <= 0)
            throw new ArgumentException("Liczba napojów musi być większa od 0.");

        double drinkVolume = vesselSizeMl * count;
        double pureAlcohol = drinkVolume * percent / 100.0;
        return new CalculationResult(drinkVolume, pureAlcohol);
    }
}