using System.Globalization;

namespace AquEzia.Domain;

/// <summary>Montant en centimes (calcul exact, sans erreur d'arrondi).</summary>
public readonly record struct Money(long Centimes)
{
    public static Money FromEuros(decimal euros) =>
        new((long)Math.Round(euros * 100m, 0, MidpointRounding.AwayFromZero));

    public decimal Euros => Centimes / 100m;

    public static Money operator +(Money a, Money b) => new(a.Centimes + b.Centimes);

    public static Money operator -(Money a, Money b) => new(a.Centimes - b.Centimes);

    public override string ToString() =>
        Euros.ToString("N2", CultureInfo.GetCultureInfo("fr-FR")) + " €";
}
