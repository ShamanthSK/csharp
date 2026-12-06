namespace Q1_QuizQuestion;

class Program
{
    static void Main(string[] args)
    {
        var questions = new List<Question>
        {
            new Question(
                "Which keyword is used to inherit a class in C#?",
                new[] { "extends", "implements", ":", "inherits" },
                correctOptionIndex: 3,
                marks: 2),
            new Question(
                "Which type does not allow inheritance?",
                new[] { "abstract", "sealed", "virtual", "partial" },
                correctOptionIndex: 2,
                marks: 2),
            new Question(
                "Which parameter modifier requires the method to assign a value before returning?",
                new[] { "ref", "in", "out", "params" },
                correctOptionIndex: 3,
                marks: 2)
        };

        int totalScore = 0;
        int maxScore = 0;

        for (int i = 0; i < questions.Count; i++)
        {
            Question q = questions[i];
            maxScore += q.Marks;

            Console.WriteLine($"\nQ{i + 1} ({q.Marks} marks):");
            q.Display();

            Console.Write($"Enter option (1-{q.Options.Length}, or press Enter for auto-sample {q.CorrectOptionIndex}): ");
            string? input = Console.ReadLine();
            int choice = string.IsNullOrWhiteSpace(input) ? q.CorrectOptionIndex : int.Parse(input);

            if (q.CheckAnswer(choice))
            {
                Console.WriteLine("Correct!");
                totalScore += q.Marks;
            }
            else
            {
                Console.WriteLine($"Incorrect. Correct answer: {q.CorrectOptionIndex}. {q.Options[q.CorrectOptionIndex - 1]}");
            }
        }

        Console.WriteLine($"\nFinal Score: {totalScore}/{maxScore}");
    }
}
