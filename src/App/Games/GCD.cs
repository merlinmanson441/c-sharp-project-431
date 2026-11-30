namespace App.Games;

public class GCD
{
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

    public static (string question, int result) GenerateQuestion()
    {
        var min = 1;
        var max = 101;
        int a = RandomGenerator.Generator(min, max);
        int b = RandomGenerator.Generator(min, max);

        var question = $"{a} {b}";
        var correctAnswer = NOD(a, b);
        return (question, correctAnswer);
    }

    // Play the game
    public static void Play()
    {
        var userName = Cli.Greeting();
        Console.WriteLine("Find the greatest common divisor of given numbers.");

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
