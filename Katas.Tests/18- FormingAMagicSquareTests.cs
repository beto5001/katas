using Katas.FormingAMagicSquare;

namespace Katas.Tests;

public class FormingAMagicSquareTests
{
    [Theory(Skip = "A solução será implementada durante a prática.")]
    [InlineData("4 9 2 3 5 7 8 1 5", 1)]
    [InlineData("4 8 2 4 5 7 6 1 6", 4)]
    [InlineData("5 3 4 1 5 8 6 4 2", 7)]
    [InlineData("8 1 6 3 5 7 4 9 2", 0)]
    [InlineData("6 1 8 7 5 3 2 9 4", 0)]
    [InlineData("4 9 2 3 5 7 8 1 6", 0)]
    [InlineData("2 9 4 7 5 3 6 1 8", 0)]
    [InlineData("8 3 4 1 5 9 6 7 2", 0)]
    [InlineData("4 3 8 9 5 1 2 7 6", 0)]
    [InlineData("6 7 2 1 5 9 8 3 4", 0)]
    [InlineData("2 7 6 9 5 1 4 3 8", 0)]
    public void Calcula_custo_minimo(string input, int expected)
    {
        int[] values = input.Split(' ').Select(int.Parse).ToArray();
        var square = Enumerable.Range(0, 3).Select(row => values.Skip(row * 3).Take(3).ToList()).ToList();
        Assert.Equal(expected, FormingAMagicSquareProgram.FormingMagicSquare(square));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1 2\n")]
    [InlineData("1 2 3 4\n")]
    [InlineData("1 x 3\n")]
    [InlineData("0 2 3\n")]
    [InlineData("1 2 10\n")]
    [InlineData("1 2 3\n4 5 6\n")]
    public void Rejeita_entrada_invalida(string input)
    {
        Assert.Contains("Informe três inteiros entre 1 e 9", ConsoleHelper.Executar(input, FormingAMagicSquareProgram.Run));
    }

    [Fact]
    public void Aceita_matriz_valida()
    {
        string output = ConsoleHelper.Executar("4 9 2\n3 5 7\n8 1 5\n", FormingAMagicSquareProgram.Run);
        Assert.DoesNotContain("Informe três inteiros entre 1 e 9", output);
    }
}
