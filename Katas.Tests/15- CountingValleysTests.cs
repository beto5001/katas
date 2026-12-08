using Katas.CountingValleys;

namespace Katas.Tests;

public class CountingValleysTests
{
    [Theory(Skip = "A solução será implementada durante a prática.")]
    [InlineData(8, "UDDDUDUU", 1)]
    [InlineData(2, "DU", 1)]
    [InlineData(2, "UD", 0)]
    [InlineData(4, "DUDU", 2)]
    [InlineData(4, "DDUU", 1)]
    [InlineData(4, "UUDD", 0)]
    [InlineData(8, "DDUUDDUU", 2)]
    [InlineData(8, "DUDUUDUD", 2)]
    [InlineData(8, "DDUDUUUD", 1)]
    [InlineData(12, "DDUUDDUDUUUD", 2)]
    [InlineData(12, "UDUDUDUDUDUD", 0)]
    public void Conta_os_vales_percorridos(int steps, string path, int expected)
    {
        Assert.Equal(expected, CountingValleysProgram.CountingValleys(steps, path));
    }

    [Theory]
    [InlineData("", "quantidade inteira positiva")]
    [InlineData("0\n", "quantidade inteira positiva")]
    [InlineData("abc\n", "quantidade inteira positiva")]
    [InlineData("2\n", "Informe um caminho")]
    [InlineData("2\nD\n", "Informe um caminho")]
    [InlineData("2\nDUU\n", "Informe um caminho")]
    [InlineData("2\nDX\n", "Informe um caminho")]
    [InlineData("2\ndu\n", "Informe um caminho")]
    public void Rejeita_entrada_invalida(string input, string message)
    {
        string output = ConsoleHelper.Executar(input, CountingValleysProgram.Run);
        Assert.Contains(message, output);
    }

    [Fact]
    public void Aceita_caminho_valido()
    {
        string output = ConsoleHelper.Executar("8\nUDDDUDUU\n", CountingValleysProgram.Run);
        Assert.DoesNotContain("Informe um caminho com", output);
    }
}
