namespace App.Games;

public class Progression
{
    public static string[] CreateRange()
    {
        var start = RandomGenerator.Generator(1, 101);
        var step = RandomGenerator.Generator(1, 11);
        var lentgth = RandomGenerator.Generator(5, 11);

        var range = new string[lentgth];

        for (var i = 0; i < lentgth; i++)
        {
            range[i] = (start + i * step).ToString();
        }
        return range;
    }

    // Generate a question for the game
    public static (string question, string result) GenerateQuestion()
    {
        var range = CreateRange();
        var randomIndex = RandomGenerator.Generator(1, range.Length + 1) - 1;
        var correctAnswer = range[randomIndex];
        range[randomIndex] = "..";
        var question = String.Join(" ", range, 0, range.Length);
        return (question, correctAnswer);
    }

    // Play the game
    public static void Play()
    {
        var userName = Cli.Greeting();
        Console.WriteLine("What number is missing in the progression?");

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
