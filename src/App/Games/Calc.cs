namespace App.Games;

public class Calc
{
    public static (string question, int result) GenerateQuestion()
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

        return (question, result);
    }

    public static void Play()
    {
        var userName = Cli.Greeting();
        Console.WriteLine("What is the result of the expression?");

        var i = 1;
        while (i <= Engine.RoundCount)
        {
            var (question, result) = GenerateQuestion();

            if (!Engine.PlayGame(question, result.ToString(), userName))
            {
                return;
            }
            i++;
        }
        Engine.Congratulations(userName);
    }
}
