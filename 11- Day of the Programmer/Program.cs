namespace Katas.DayOfTheProgrammer;

public static class DayOfTheProgrammerProgram
{
    public static void Main() => Run();

    public static void Run()
    {
        Console.Write("Informe o ano (1700 a 2700): ");

        if (!int.TryParse(Console.ReadLine(), out int year) || year < 1700 || year > 2700)
        {
            Console.WriteLine("Informe um ano inteiro entre 1700 e 2700.");
            return;
        }

        // TODO: imprima DayOfProgrammer(year) após implementar a solução.
    }

    /// <summary>
    /// Retorna a data do 256º dia do ano no formato dd.mm.yyyy, conforme o calendário russo.
    /// De 1700 a 1917, considere o calendário juliano; a partir de 1919, o gregoriano.
    /// Em 1918, o dia seguinte a 31 de janeiro foi 14 de fevereiro.
    /// Enunciado: https://www.hackerrank.com/challenges/day-of-the-programmer/problem
    /// </summary>
    public static string DayOfProgrammer(int year)
    {
        if (year >= 1700 && year <= 1917)
            return CalcularComCalendarioJuliano(year);
        else if (year == 1918)
            return CalcularComAnoDeTransicao(year);
        else if (year >= 1919 && year <= 2700)
            return CalcularComCalendarioGregoriano(year);
        else return string.Empty;
    }

    private static string CalcularComCalendarioGregoriano(int year)
    {
        if (year % 400 == 0 || (year % 4 == 0 && year % 100 != 0))
            return $"12.09.{year}";

        return $"13.09.{year}";
    }

    private static string CalcularComAnoDeTransicao(int year)
    {
        return "26.09.1918";
    }

    public static string CalcularComCalendarioJuliano(int year)
    {
        if (year % 4 == 0)
            return $"12.09.{year}";

        return $"13.09.{year}";
    }
}
