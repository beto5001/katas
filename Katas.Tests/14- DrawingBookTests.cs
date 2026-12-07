using Katas.DrawingBook;

namespace Katas.Tests;

public class DrawingBookTests
{
    [Theory(Skip = "A solução será implementada durante a prática.")]
    [InlineData(6, 2, 1)]
    [InlineData(5, 4, 0)]
    [InlineData(1, 1, 0)]
    [InlineData(2, 1, 0)]
    [InlineData(2, 2, 0)]
    [InlineData(6, 5, 1)]
    [InlineData(7, 6, 0)]
    [InlineData(10, 4, 2)]
    [InlineData(10, 8, 1)]
    [InlineData(11, 5, 2)]
    [InlineData(100000, 99999, 1)]
    public void Conta_o_minimo_de_viradas(int pages, int target, int expected)
    {
        Assert.Equal(expected, DrawingBookProgram.PageCount(pages, target));
    }

    [Theory]
    [InlineData("", "quantidade inteira positiva")]
    [InlineData("0\n", "quantidade inteira positiva")]
    [InlineData("abc\n", "quantidade inteira positiva")]
    [InlineData("5\n", "página válida")]
    [InlineData("5\n0\n", "página válida")]
    [InlineData("5\n6\n", "página válida")]
    [InlineData("5\nx\n", "página válida")]
    public void Rejeita_entrada_invalida(string input, string message)
    {
        string output = ConsoleHelper.Executar(input, DrawingBookProgram.Run);
        Assert.Contains(message, output);
    }
}
