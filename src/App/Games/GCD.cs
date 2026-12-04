namespace App.Games;

public class GCD
{
    public static string Description { get; } =
        "Find the greatest common divisor of given numbers.";

    public static int NOD(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
        {
            var rest = a % b;
            a = b;
            b = rest;
        }
        return a;
    }

    public static (string question, string result) GenerateQuestion()
    {
        var min = 1;
        var max = 101;
        int a = RandomGenerator.Generator(min, max);
        int b = RandomGenerator.Generator(min, max);

        var question = $"{a} {b}";
        var correctAnswer = NOD(a, b);
        return (question, correctAnswer.ToString());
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
