namespace App.Games;

public class Prime
{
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

    public static string GenerateQuestion()
    {
        var random = RandomGenerator.Generator(1, 101);
        return random.ToString();
    }

    public static string CorrectAnswer(string question)
    {
        if (int.TryParse(question, out int num))
        {
            return IsPrime(num) ? "yes" : "no";
        }
        return "no";
    }

    // Play the game
    public static void Play()
    {
        var userName = Cli.Greeting();
        Console.WriteLine("Answer 'yes' if given number is prime. Otherwise answer 'no'.");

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
