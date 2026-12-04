namespace App.Games;

public class Progression
{
    private static string Description { get; } = "What number is missing in the progression?";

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
