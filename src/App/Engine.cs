namespace App;

public class Engine
{
    // Number of rounds in the game
    public const int RoundCount = 3;

    // Check if the user's answer is correct
    public static void AnswerCorrect()
    {
        Console.WriteLine("Correct!");
    }

    // Congratulate the user for winning the game
    public static void Congratulations(string name)
    {
        Console.WriteLine($"Congratulations, {name}!");
    }

    // Inform the user that their answer is wrong and provide the correct answer
    public static void AnswerWrong(string? userAnswer, string correctAnswer, string name)
    {
        Console.WriteLine(
            $"'{userAnswer}' is wrong answer :(. Correct answer was '{correctAnswer}'."
        );
        Console.WriteLine($"Let's try again, {name}!");
    }

    // Check if the user's answer is correct
    public static bool CheckAnswer(string? userAnswer, string correctAnswer)
    {
        return userAnswer == correctAnswer;
    }

    // Run the game with the provided questions and answers
    public static void RunGame(string[][] play, string userName)
    {
        for (int i = 0; i < RoundCount; i++)
        {
            var question = play[i][0];
            var correctAnswer = play[i][1];

            Console.WriteLine($"Question: {question}");
            Console.Write("Your answer: ");
            var userAnswer = Console.ReadLine();
            if (CheckAnswer(userAnswer, correctAnswer))
            {
                AnswerCorrect();
            }
            else
            {
                AnswerWrong(userAnswer, correctAnswer, userName);
                break;
            }

            if (i == 2)
                Congratulations(userName);
        }
    }
}
