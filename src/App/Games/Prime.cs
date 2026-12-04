namespace App.Games;

public class Prime
{
    private static string Description { get; } =
        "Answer 'yes' if given number is prime. Otherwise answer 'no'.";

    public static bool IsPrime(int number)
    {
        if (number <= 1)
        {
            return false;
        }

        if (number == 2)
        {
            return true;
        }

        if (number % 2 == 0)
        {
            return false;
        }

        for (int i = 3; i <= Math.Sqrt(number); i += 2)
        {
            if (number % i == 0)
            {
                return false;
            }
        }

        return true;
    }

    public static (string question, string result) GenerateQuestion()
    {
        var random = RandomGenerator.Generator(1, 101);
        var qustion = random.ToString();

        var result = IsPrime(random) ? "yes" : "no";

        return (qustion, result);
    }

    public static void Play()
    {
        string[][] play = new string[Engine.RoundCount][];

        for (int i = 0; i < Engine.RoundCount; i++)
        {
            play[i] = new string[2];
            var (question, result) = GenerateQuestion();
            play[i][0] = question;
            play[i][1] = result;
        }

        var userName = Cli.Greeting();
        Engine.RunGame(Description, play, userName);
    }
}
