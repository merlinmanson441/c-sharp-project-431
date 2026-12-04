namespace App.Games;

public class Calc
{
    private static string Description { get; } = "What is the result of the expression?";

    public static (string question, string result) GenerateQuestion()
    {
        var min = 1;
        var max = 101;
        int a = RandomGenerator.Generator(min, max);
        int b = RandomGenerator.Generator(min, max);
        int operation = RandomGenerator.Generator(1, 4);

        string symbol = operation switch
        {
            1 => "+",
            2 => "-",
            3 => "*",
            _ => throw new ArgumentException("Неизвестная операция"),
        };

        int result = operation switch
        {
            1 => a + b,
            2 => a - b,
            3 => a * b,
            _ => throw new ArgumentException("Неизвестная операция"),
        };
        var question = $"{a} {symbol} {b}";

        return (question, result.ToString());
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
