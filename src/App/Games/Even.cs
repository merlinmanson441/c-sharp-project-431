namespace App.Games;

public class Even
{
    public static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    public static string GenerateQuestion()
    {
        var random = RandomGenerator.Generator(1, 101);
        return random.ToString();
    }

    public static string CorrectAnswer(string question)
    {
        if (int.TryParse(question, out int num))
        {
            return IsEven(num) ? "yes" : "no";
        }
        return "no";
    }

    // Play the game
    public static void Play()
    {
        var userName = Cli.Greeting();
        Console.WriteLine("Answer 'yes' if the number is even, otherwise answer 'no'.");

        var i = 1;
        while (i <= Engine.RoundCount)
        {
            var question = GenerateQuestion();
            string? correctAnswer = CorrectAnswer(question);

            if (!Engine.PlayGame(question, correctAnswer, userName))
            {
                return;
            }
            i++;
        }
        Engine.Congratulations(userName);
    }
}
