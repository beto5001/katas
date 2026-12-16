using Katas.TheHurdleRace;

namespace Katas.Tests;

public class TheHurdleRaceTests
{
    [Theory(Skip = "A função HurdleRace ainda será implementada.")]
    [InlineData(4, "1 6 3 5 2", 2)]
    [InlineData(7, "2 5 4 5 2", 0)]
    [InlineData(1, "1", 0)]
    [InlineData(1, "2", 1)]
    [InlineData(100, "100", 0)]
    [InlineData(1, "100", 99)]
    [InlineData(5, "5 5 5", 0)]
    [InlineData(5, "6 6 2", 1)]
    [InlineData(4, "9 1 2", 5)]
    [InlineData(4, "1 2 9", 5)]
    [InlineData(10, "1 2 3", 0)]
    public void Retorna_doses_minimas(int k, string heights, int expected)
    {
        List<int> height = heights.Split(' ').Select(int.Parse).ToList();
        Assert.Equal(expected, TheHurdleRaceProgram.HurdleRace(k, height));
    }

    [Theory]
    [InlineData("0 4\n")]
    [InlineData("2 0\n")]
    [InlineData("x 4\n")]
    [InlineData("2\n")]
    public void Rejeita_primeira_linha_invalida(string input)
    {
        Assert.Contains("Informe uma quantidade e uma altura de salto válidas.", ConsoleHelper.Executar(input, TheHurdleRaceProgram.Run));
    }

    [Theory]
    [InlineData("2 4\n1\n")]
    [InlineData("2 4\n1 x\n")]
    [InlineData("1 4\n0\n")]
    public void Rejeita_alturas_invalidas(string input)
    {
        Assert.Contains("Informe a quantidade correta de alturas válidas.", ConsoleHelper.Executar(input, TheHurdleRaceProgram.Run));
    }

    [Fact]
    public void Aceita_entrada_valida()
    {
        string output = ConsoleHelper.Executar("5 4\n1 6 3 5 2\n", TheHurdleRaceProgram.Run);
        Assert.DoesNotContain("Informe uma quantidade e uma altura de salto válidas.", output);
        Assert.DoesNotContain("Informe a quantidade correta de alturas válidas.", output);
    }
}
