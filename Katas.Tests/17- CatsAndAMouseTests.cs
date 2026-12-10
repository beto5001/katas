using Katas.CatsAndAMouse;

namespace Katas.Tests;

public class CatsAndAMouseTests
{
    [Theory(Skip = "A solução será implementada durante a prática.")]
    [InlineData(1, 2, 3, "Cat B")]
    [InlineData(1, 3, 2, "Mouse C")]
    [InlineData(2, 1, 3, "Cat A")]
    [InlineData(3, 2, 1, "Cat B")]
    [InlineData(2, 3, 1, "Cat A")]
    [InlineData(1, 4, 2, "Cat A")]
    [InlineData(1, 4, 3, "Cat B")]
    [InlineData(2, 2, 5, "Mouse C")]
    [InlineData(5, 1, 5, "Cat A")]
    [InlineData(1, 5, 5, "Cat B")]
    [InlineData(1, 100, 1, "Cat A")]
    [InlineData(1, 99, 50, "Mouse C")]
    public void Identifica_quem_chega_primeiro(int x, int y, int z, string expected)
    {
        Assert.Equal(expected, CatsAndAMouseProgram.CatAndMouse(x, y, z));
    }

    [Theory]
    [InlineData("", "quantidade positiva")]
    [InlineData("0\n", "quantidade positiva")]
    [InlineData("2\n1 2\n", "três posições inteiras")]
    [InlineData("1\n1 x 3\n", "três posições inteiras")]
    [InlineData("2\n1 2 3\n", "três posições inteiras")]
    public void Rejeita_entrada_invalida(string input, string message)
    {
        Assert.Contains(message, ConsoleHelper.Executar(input, CatsAndAMouseProgram.Run));
    }

    [Fact]
    public void Aceita_consultas_do_enunciado()
    {
        string output = ConsoleHelper.Executar("2\n1 2 3\n1 3 2\n", CatsAndAMouseProgram.Run);
        Assert.DoesNotContain("três posições inteiras", output);
    }
}
