class AoC2026Day1
{

    public static void Part1()
    {
        int day = 1;
        int answer = 1;

        string[] input = readInput(day, false);

        var keyValues = new Dictionary<int, int>();

        foreach (var line in input)
        {
            int IdNumber = Int32.Parse(line);

            if (keyValues.TryGetValue(IdNumber, out int currentvalue))
            {
                keyValues[IdNumber] = ++currentvalue;
            }
            else
            {
                keyValues.Add(IdNumber, 1);
            }
        }

        var sorted = keyValues.OrderByDescending(x => x.Value).Take(3).ToList();

        foreach(var pair in sorted)
        {
            answer *= pair.Key;
        }

        Console.WriteLine($"The answer of day {day} = {answer}");
    }

    public static void Part2()
    {
        int day = 1;
        int answer = 1;

        string[] input = readInput(day, false);

        var keyValues = new Dictionary<int, int>();

        foreach (var line in input)
        {
            int IdNumber = Int32.Parse(line);

            if (keyValues.TryGetValue(IdNumber, out int currentvalue))
            {
                keyValues[IdNumber] = ++currentvalue;
            }
            else
            {
                keyValues.Add(IdNumber, 1);
            }
        }

        var sorted = keyValues.OrderByDescending(x => x.Value).TakeLast(3).ToList();

        foreach (var pair in sorted)
        {
            answer *= pair.Key;
        }

        Console.WriteLine($"The answer of day {day} = {answer}");
    }

    public static string[] readInput(int day, bool useExample)
    {
        if (useExample)
        {
            string[] exampleInput = File.ReadAllLines($"./puzzleInputFiles/exampleInputDay{day}.txt");
            return exampleInput;
        }
        else
        {
            string[] puzzleInput = File.ReadAllLines($"./puzzleInputFiles/puzzleInputDay{day}.txt");
            return puzzleInput;
        }
    }

}


