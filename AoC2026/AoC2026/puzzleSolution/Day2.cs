class AoC2026Day2
{

    public static void Part1()
    {
        int day = 2;
        int answer = 0;

        string[] input = readInput(day, false);
        char[] robotProgram = input[0].ToArray();

        var searchmapping = new Dictionary<char, string>()
        {
            {'r', "oygbvr"},
            {'o', "ygbvro"},
            {'y', "gbvroy"},
            {'g', "bvroyg"},
            {'b', "vroygb"},
            {'v', "roygbv"}
        };

        char currentWaypoint = 'r';

        for (int i = 0; i < robotProgram.Count(); i++)
        {
            string nextwaypoints = searchmapping[currentWaypoint];
            
            int steps = 1 + nextwaypoints.IndexOf(robotProgram[i]);
            answer += steps;

            currentWaypoint = robotProgram[i];
        }

        Console.WriteLine($"The answer of day {day} = {answer}");
    }

    public static void Part2()
    {
        int day = 2;
        int answer = 0;

        string[] input = readInput(day, false);

        char[] robotProgram = input[0].ToArray();

        var availableWaypoints = new Dictionary<char, int>
        {
            {'r', 0},
            {'o', 0},
            {'y', 0},
            {'g', 0},
            {'b', 0},
            {'v', 0}
        };

        var searchmapping = new Dictionary<char, string>()
        {
            {'r', "oygbvr"},
            {'o', "ygbvro"},
            {'y', "gbvroy"},
            {'g', "bvroyg"},
            {'b', "vroygb"},
            {'v', "roygbv"}
        };

        // Count the occurrences of each waypoint in the robot program
        for (int i = 0; i < robotProgram.Count(); i++)
        {
            availableWaypoints[robotProgram[i]]++;
        }

        // Rearrange the robot program based on the available waypoints
        char currentWaypoint = 'r';
        //availableWaypoints[currentWaypoint]--;

        for (int i = 0; i < robotProgram.Count(); i++)
        {
            string pointset = searchmapping[currentWaypoint];
            
            for(int j = pointset.Length-1; j > 0; j--)
            {
                if (availableWaypoints[pointset[j]] > 0)
                {
                    currentWaypoint = pointset[j];
                    availableWaypoints[pointset[j]]--;
                    answer = answer + 1 + j;
                    break;
                }
            }
            Console.WriteLine($"Current waypoint: {currentWaypoint}, Answer: {answer}");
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


