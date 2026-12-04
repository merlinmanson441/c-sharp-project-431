namespace App.Games;

public class Even
{
    private static string Description { get; } =
        "Answer 'yes' if the number is even, otherwise answer 'no'.";

    public static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    public static (string question, string result) GenerateQuestion()
    {
        var random = RandomGenerator.Generator(1, 101);
        var qustion = random.ToString();

        var result = IsEven(random) ? "yes" : "no";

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
