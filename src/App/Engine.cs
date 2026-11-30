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

    // Process the user's answer and provide feedback
    public static bool PlayGame(string question, string correctAnswer, string userName)
    {
        Console.WriteLine($"Question: {question}");
        Console.Write("Your answer: ");
        var userAnswer = Console.ReadLine();
        if (CheckAnswer(userAnswer, correctAnswer))
        {
            AnswerCorrect();
            return true;
        }
        else
        {
            AnswerWrong(userAnswer, correctAnswer, userName);
            return false;
        }
    }
}
