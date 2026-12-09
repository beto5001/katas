using Katas.ElectronicsShop;

namespace Katas.Tests;

public class ElectronicsShopTests
{
    [Theory(Skip = "A solução será implementada durante a prática.")]
    [InlineData(new int[] { 3, 1 }, new int[] { 5, 2, 8 }, 10, 9)]
    [InlineData(new int[] { 4 }, new int[] { 5 }, 5, -1)]
    [InlineData(new int[] { 4 }, new int[] { 5 }, 9, 9)]
    [InlineData(new int[] { 1 }, new int[] { 1 }, 2, 2)]
    [InlineData(new int[] { 2, 4 }, new int[] { 3, 5 }, 20, 9)]
    [InlineData(new int[] { 8, 3 }, new int[] { 7, 2 }, 10, 10)]
    [InlineData(new int[] { 9, 8 }, new int[] { 9, 8 }, 10, -1)]
    [InlineData(new int[] { 2, 2 }, new int[] { 3, 3 }, 5, 5)]
    [InlineData(new int[] { 5, 1 }, new int[] { 4, 2 }, 6, 6)]
    [InlineData(new int[] { 1, 10 }, new int[] { 1, 10 }, 11, 11)]
    public void Encontra_maior_gasto(int[] keyboards, int[] drives, int budget, int expected)
    {
        Assert.Equal(expected, ElectronicsShopProgram.GetMoneySpent(keyboards, drives, budget));
    }

    [Theory]
    [InlineData("", "três inteiros positivos")]
    [InlineData("10 2\n", "três inteiros positivos")]
    [InlineData("0 1 1\n", "três inteiros positivos")]
    [InlineData("10 2 1\n3\n", "preços positivos para teclados")]
    [InlineData("10 1 1\n0\n", "preços positivos para teclados")]
    [InlineData("10 1 2\n3\n5 x\n", "preços positivos para drives")]
    [InlineData("10 1 1\n3\n", "preços positivos para drives")]
    public void Rejeita_entrada_invalida(string input, string message)
    {
        Assert.Contains(message, ConsoleHelper.Executar(input, ElectronicsShopProgram.Run));
    }

    [Fact]
    public void Aceita_entrada_do_enunciado()
    {
        string output = ConsoleHelper.Executar("10 2 3\n3 1\n5 2 8\n", ElectronicsShopProgram.Run);
        Assert.DoesNotContain("preços positivos", output);
    }
}
