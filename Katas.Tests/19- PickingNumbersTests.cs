using Katas.PickingNumbers;

namespace Katas.Tests;

public class PickingNumbersTests
{
    [Theory(Skip = "A função PickingNumbers ainda será implementada no kata.")]
    [InlineData("4 6 5 3 3 1", 3)]
    [InlineData("1 2 2 3 1 2", 5)]
    [InlineData("1 1", 2)]
    [InlineData("1 2", 2)]
    [InlineData("99 99", 2)]
    [InlineData("98 99 98", 3)]
    [InlineData("1 1 3 3", 2)]
    [InlineData("1 2 3 4 5", 2)]
    [InlineData("5 5 5 5", 4)]
    [InlineData("4 1 4 2 4 2", 3)]
    [InlineData("10 11 11 12 12 12", 5)]
    public void Retorna_tamanho_da_maior_selecao(string input, int expected)
    {
        var numbers = input.Split(' ').Select(int.Parse).ToList();
        Assert.Equal(expected, PickingNumbersProgram.PickingNumbers(numbers));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1\n")]
    [InlineData("101\n")]
    [InlineData("abc\n")]
    public void Rejeita_quantidade_invalida(string input)
    {
        Assert.Contains("Informe uma quantidade entre 2 e 100", ConsoleHelper.Executar(input, PickingNumbersProgram.Run));
    }

    [Theory]
    [InlineData("2\n1\n")]
    [InlineData("2\n1 2 3\n")]
    [InlineData("2\n1 x\n")]
    [InlineData("2\n0 1\n")]
    [InlineData("2\n1 100\n")]
    public void Rejeita_numeros_invalidos(string input)
    {
        Assert.Contains("Informe a quantidade indicada de inteiros entre 1 e 99", ConsoleHelper.Executar(input, PickingNumbersProgram.Run));
    }

    [Fact]
    public void Aceita_entrada_valida()
    {
        string output = ConsoleHelper.Executar("6\n4 6 5 3 3 1\n", PickingNumbersProgram.Run);
        Assert.DoesNotContain("Informe a quantidade indicada de inteiros", output);
    }
}
