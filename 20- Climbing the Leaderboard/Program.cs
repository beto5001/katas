namespace Katas.ClimbingTheLeaderboard;

public static class ClimbingTheLeaderboardProgram
{
    public static void Main() => Run();

    public static void Run()
    {
        Console.Write("Informe a quantidade de pontuações no ranking: ");
        if (!int.TryParse(Console.ReadLine(), out int rankedCount) || rankedCount < 1 || rankedCount > 200000)
        {
            Console.WriteLine("Informe uma quantidade entre 1 e 200000.");
            return;
        }

        Console.Write("Informe as pontuações do ranking em ordem decrescente: ");
        if (!TryReadScores(rankedCount, out List<int> ranked) ||
            ranked.Zip(ranked.Skip(1), (a, b) => a >= b).Any(ordered => !ordered))
        {
            Console.WriteLine("Informe as pontuações do ranking em ordem decrescente.");
            return;
        }

        Console.Write("Informe a quantidade de jogos: ");
        if (!int.TryParse(Console.ReadLine(), out int playerCount) || playerCount < 1 || playerCount > 200000)
        {
            Console.WriteLine("Informe uma quantidade entre 1 e 200000.");
            return;
        }

        Console.Write("Informe as pontuações do jogador em ordem crescente: ");
        if (!TryReadScores(playerCount, out List<int> player) ||
            player.Zip(player.Skip(1), (a, b) => a <= b).Any(ordered => !ordered))
        {
            Console.WriteLine("Informe as pontuações do jogador em ordem crescente.");
            return;
        }

        List<int> positions = ClimbingLeaderboard(ranked, player);
        Console.WriteLine(string.Join(Environment.NewLine, positions));
    }

    private static bool TryReadScores(int count, out List<int> scores)
    {
        scores = new List<int>();
        string[] parts = (Console.ReadLine() ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != count) return false;

        foreach (string part in parts)
        {
            if (!int.TryParse(part, out int score) || score < 0 || score > 1000000000) return false;
            scores.Add(score);
        }

        return true;
    }

    /// <summary>
    /// Retorna a classificação densa do jogador após cada pontuação.
    /// Enunciado: https://www.hackerrank.com/challenges/climbing-the-leaderboard/problem
    /// </summary>
    public static List<int> ClimbingLeaderboard(List<int> ranked, List<int> player)
    {
        return GetRanks(ranked, player).ToList();
    }

    private static IEnumerable<int> GetRanks(List<int> ranked, List<int> player)
    {
        List<int> distinctRanked = ranked.Distinct().ToList();
        int index = distinctRanked.Count - 1;

        foreach (int score in player)
        {
            while (index >= 0 && distinctRanked[index] <= score)
                index--;

            yield return index + 2;
        }
    }
    public static List<int> ClimbingLeaderboardPrimeiraSolucao(List<int> ranked, List<int> player)
    {
        List<int> positionsPerRound = [];

        foreach (int points in player)
        {
            int position = ranked.IndexOf(points);

            if (position == -1)
            {
                ranked.Add(points);
                ranked.Sort((a, b) => b.CompareTo(a));
                position = ranked.IndexOf(points);
            }
        }

        return positionsPerRound;
    }
}
