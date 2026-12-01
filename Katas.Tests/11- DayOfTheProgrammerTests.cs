using Katas.DayOfTheProgrammer;

namespace Katas.Tests;

public class DayOfTheProgrammerTests
{
    [Theory]
    [InlineData(2017, "13.09.2017")]
    [InlineData(2016, "12.09.2016")]
    [InlineData(1800, "12.09.1800")]
    [InlineData(1700, "12.09.1700")]
    [InlineData(1701, "13.09.1701")]
    [InlineData(1900, "12.09.1900")]
    [InlineData(1916, "12.09.1916")]
    [InlineData(1917, "13.09.1917")]
    [InlineData(1918, "26.09.1918")]
    [InlineData(1919, "13.09.1919")]
    [InlineData(1920, "12.09.1920")]
    [InlineData(2000, "12.09.2000")]
    [InlineData(2100, "13.09.2100")]
    [InlineData(2400, "12.09.2400")]
    [InlineData(2700, "13.09.2700")]
    public void Data_considera_calendarios_transicao_e_limites(int year, string expected) =>
        Assert.Equal(expected, DayOfTheProgrammerProgram.DayOfProgrammer(year));

    [Theory]
    [InlineData("")]
    [InlineData("\n")]
    [InlineData("abc\n")]
    [InlineData("2016.5\n")]
    [InlineData("2016 2017\n")]
    [InlineData("1699\n")]
    [InlineData("2701\n")]
    [InlineData("2147483648\n")]
    public void Entrada_rejeita_ano_invalido(string input)
    {
        string output = ConsoleHelper.Executar(input, DayOfTheProgrammerProgram.Run);

        Assert.Contains("Informe um ano inteiro entre 1700 e 2700.", output);
    }

    [Theory]
    [InlineData("1700\n")]
    [InlineData("1918\n")]
    [InlineData("2700\n")]
    public void Entrada_aceita_ano_valido_sem_executar_solucao_pendente(string input)
    {
        string output = ConsoleHelper.Executar(input, DayOfTheProgrammerProgram.Run);

        Assert.Equal("Informe o ano (1700 a 2700): ", output);
    }
}
