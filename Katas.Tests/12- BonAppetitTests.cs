using Katas.BonAppetit;

namespace Katas.Tests;

public class BonAppetitTests
{
    [Theory(Skip = "Aguardando a implementação de BonAppetit para a prática do kata.")]
    [InlineData(new int[] { 3, 10, 2, 9 }, 1, 12, "5")]
    [InlineData(new int[] { 3, 10, 2, 9 }, 1, 7, "Bon Appetit")]
    [InlineData(new int[] { 4, 2, 6 }, 0, 6, "2")]
    [InlineData(new int[] { 4, 2, 6 }, 2, 3, "Bon Appetit")]
    [InlineData(new int[] { 2, 8 }, 0, 5, "1")]
    [InlineData(new int[] { 2, 8 }, 1, 1, "Bon Appetit")]
    [InlineData(new int[] { 0, 4, 6 }, 0, 5, "Bon Appetit")]
    [InlineData(new int[] { 10, 0, 10 }, 1, 10, "Bon Appetit")]
    [InlineData(new int[] { 100, 200, 300 }, 2, 300, "150")]
    [InlineData(new int[] { 2 }, 0, 1, "1")]
    public void Imprime_divisao_ou_reembolso(int[] bill, int excludedIndex, int charged, string expected)
    {
        string output = ConsoleHelper.Executar("", () => BonAppetitProgram.BonAppetit(bill.ToList(), excludedIndex, charged));
        Assert.Equal(expected, output.Trim());
    }

    [Theory]
    [InlineData("", "quantidade positiva")]
    [InlineData("2 2\n", "quantidade positiva")]
    [InlineData("2 -1\n", "quantidade positiva")]
    [InlineData("2 0\n3\n", "preços inteiros")]
    [InlineData("2 0\n3 x\n", "preços inteiros")]
    [InlineData("2 0\n3 4\n-1\n", "valor inteiro")]
    public void Rejeita_entrada_invalida(string input, string message)
    {
        string output = ConsoleHelper.Executar(input, BonAppetitProgram.Run);
        Assert.Contains(message, output);
    }

    [Fact]
    public void Aceita_entrada_valida_sem_executar_solucao_pendente()
    {
        string output = ConsoleHelper.Executar("4 1\n3 10 2 9\n12\n", BonAppetitProgram.Run);
        Assert.EndsWith("Informe o valor pago por Anna: ", output);
    }
}
