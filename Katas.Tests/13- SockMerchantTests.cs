using Katas.SockMerchant;

namespace Katas.Tests;

public class SockMerchantTests
{
    [Theory]
    [InlineData(new int[] { 10, 20, 20, 10, 10, 30, 50, 10, 20 }, 3)]
    [InlineData(new int[] { 1 }, 0)]
    [InlineData(new int[] { 1, 1 }, 1)]
    [InlineData(new int[] { 1, 2 }, 0)]
    [InlineData(new int[] { 1, 1, 1 }, 1)]
    [InlineData(new int[] { 1, 1, 1, 1 }, 2)]
    [InlineData(new int[] { 1, 2, 3, 4 }, 0)]
    [InlineData(new int[] { 1, 2, 1, 2 }, 2)]
    [InlineData(new int[] { 1, 1, 1, 2, 2, 2 }, 2)]
    [InlineData(new int[] { 100, 100, 1, 1, 1 }, 2)]
    public void Conta_pares_por_cor(int[] colors, int expected)
    {
        Assert.Equal(expected, SockMerchantProgram.SockMerchant(colors.Length, colors.ToList()));
    }

    [Theory]
    [InlineData("", "quantidade inteira positiva")]
    [InlineData("0\n", "quantidade inteira positiva")]
    [InlineData("abc\n", "quantidade inteira positiva")]
    [InlineData("2\n1\n", "cor inteira")]
    [InlineData("2\n1 x\n", "cor inteira")]
    [InlineData("1\n1 2\n", "cor inteira")]
    public void Rejeita_entrada_invalida(string input, string message)
    {
        string output = ConsoleHelper.Executar(input, SockMerchantProgram.Run);
        Assert.Contains(message, output);
    }

    [Fact]
    public void Imprime_resultado_para_entrada_valida()
    {
        string output = ConsoleHelper.Executar("9\n10 20 20 10 10 30 50 10 20\n", SockMerchantProgram.Run);
        Assert.EndsWith($"3{Environment.NewLine}", output);
    }
}
