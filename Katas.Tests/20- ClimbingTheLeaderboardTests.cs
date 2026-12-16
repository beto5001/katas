using Katas.ClimbingTheLeaderboard;

namespace Katas.Tests;

public class ClimbingTheLeaderboardTests
{
    [Theory]
    [InlineData("100 100 50 40 40 20 10", "5 25 50 120", "6 4 2 1")]
    [InlineData("100 90 90 80 75 60", "50 65 77 90 102", "6 5 4 2 1")]
    [InlineData("100 90 90 80", "70 80 105", "4 3 1")]
    [InlineData("100", "0", "2")]
    [InlineData("100", "100", "1")]
    [InlineData("100", "101", "1")]
    [InlineData("100 100 100", "99 100 101", "2 1 1")]
    [InlineData("100 80 60", "60 60 80 80", "3 3 2 2")]
    [InlineData("100 90 80", "81 89", "3 3")]
    [InlineData("1000000000 0", "0 1000000000", "2 1")]
    [InlineData("10 9 8 7", "0 11", "5 1")]
    public void Retorna_classificacoes(string ranked, string player, string expected)
    {
        static List<int> Parse(string value) => value.Split(' ').Select(int.Parse).ToList();
        Assert.Equal(Parse(expected), ClimbingTheLeaderboardProgram.ClimbingLeaderboard(Parse(ranked), Parse(player)));
    }

    [Theory]
    [InlineData("0\n")]
    [InlineData("200001\n")]
    [InlineData("1\n10\n0\n")]
    [InlineData("1\n10\nabc\n")]
    public void Rejeita_quantidade_invalida(string input)
    {
        Assert.Contains("Informe uma quantidade entre 1 e 200000", ConsoleHelper.Executar(input, ClimbingTheLeaderboardProgram.Run));
    }

    [Theory]
    [InlineData("2\n10\n")]
    [InlineData("2\n10 x\n")]
    [InlineData("2\n10 11\n")]
    [InlineData("1\n-1\n")]
    [InlineData("1\n1000000001\n")]
    public void Rejeita_ranking_invalido(string input)
    {
        Assert.Contains("Informe as pontuações do ranking em ordem decrescente.", ConsoleHelper.Executar(input, ClimbingTheLeaderboardProgram.Run));
    }

    [Theory]
    [InlineData("1\n10\n2\n1\n")]
    [InlineData("1\n10\n2\n2 1\n")]
    [InlineData("1\n10\n1\n-1\n")]
    [InlineData("1\n10\n1\nx\n")]
    public void Rejeita_pontuacoes_invalidas_do_jogador(string input)
    {
        Assert.Contains("Informe as pontuações do jogador em ordem crescente.", ConsoleHelper.Executar(input, ClimbingTheLeaderboardProgram.Run));
    }

    [Fact]
    public void Aceita_entrada_valida()
    {
        string output = ConsoleHelper.Executar("7\n100 100 50 40 40 20 10\n4\n5 25 50 120\n", ClimbingTheLeaderboardProgram.Run);
        Assert.DoesNotContain("Informe uma quantidade entre", output);
        Assert.DoesNotContain("ordem crescente.", output);
        Assert.DoesNotContain("ordem decrescente.", output);
    }

    [Fact]
    public void Exibe_as_classificacoes_no_console()
    {
        string output = ConsoleHelper.Executar("1\n100\n2\n100 101\n", ClimbingTheLeaderboardProgram.Run);
        Assert.EndsWith($"1{Environment.NewLine}1{Environment.NewLine}", output);
    }
}
