using AquEzia.Domain;
using Xunit;

namespace AquEzia.Domain.Tests;

public class MoneyTests
{
    [Fact]
    public void FromEuros_arrondit_au_centime_superieur_a_la_moitie()
    {
        Assert.Equal(1235L, Money.FromEuros(12.345m).Centimes);
    }

    [Fact]
    public void Addition_est_exacte()
    {
        var total = Money.FromEuros(0.10m) + Money.FromEuros(0.20m);
        Assert.Equal(30L, total.Centimes);
    }
}
