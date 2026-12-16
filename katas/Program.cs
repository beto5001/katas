using Katas.BirthdayCakeCandles;

(string Name, Action Run)[] katas =
{
    ("Birthday Cake Candles", BirthdayCakeCandlesProgram.Run),
    ("Time Conversion", Katas.TimeConversion.TimeConversionProgram.Run),
    ("Grading Students", Katas.GradingStudents.GradingStudentsProgram.Run),
    ("Apple and Orange", Katas.AppleAndOrange.AppleAndOrangeProgram.Run),
    ("Kangaroo", Katas.Kangaroo.KangarooProgram.Run),
    ("Between Two Sets", Katas.BetweenTwoSets.BetweenTwoSetsProgram.Run),
    ("Breaking the Records", Katas.BreakingTheRecords.BreakingTheRecordsProgram.Run),
    ("Subarray Division", Katas.SubarrayDivision.SubarrayDivisionProgram.Run),
    ("Divisible Sum Pairs", Katas.DivisibleSumPairs.DivisibleSumPairsProgram.Run),
    ("Migratory Birds", Katas.MigratoryBirds.MigratoryBirdsProgram.Run),
    ("Day of the Programmer", Katas.DayOfTheProgrammer.DayOfTheProgrammerProgram.Run),
    ("Bon Appetit", Katas.BonAppetit.BonAppetitProgram.Run),
    ("Sock Merchant", Katas.SockMerchant.SockMerchantProgram.Run),
    ("Drawing Book", Katas.DrawingBook.DrawingBookProgram.Run),
    ("Counting Valleys", Katas.CountingValleys.CountingValleysProgram.Run),
    ("Electronics Shop", Katas.ElectronicsShop.ElectronicsShopProgram.Run),
    ("Cats and a Mouse", Katas.CatsAndAMouse.CatsAndAMouseProgram.Run),
    ("Forming a Magic Square", Katas.FormingAMagicSquare.FormingAMagicSquareProgram.Run),
    ("Picking Numbers", Katas.PickingNumbers.PickingNumbersProgram.Run),
    ("Climbing the Leaderboard", Katas.ClimbingTheLeaderboard.ClimbingTheLeaderboardProgram.Run),
    ("The Hurdle Race", Katas.TheHurdleRace.TheHurdleRaceProgram.Run)
};

while (true)
{
    Console.WriteLine("\n=== Katas ===");

    for (int index = 0; index < katas.Length; index++)
    {
        Console.WriteLine($"{index + 1}. {katas[index].Name}");
    }

    Console.WriteLine("0. Sair");
    Console.Write("Escolha um kata: ");

    string? input = Console.ReadLine();

    if (input is null || input.Trim() == "0")
    {
        break;
    }

    if (!int.TryParse(input, out int choice) || choice < 1 || choice > katas.Length)
    {
        Console.WriteLine("Opção inválida.");
        continue;
    }

    katas[choice - 1].Run();
}
