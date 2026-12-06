namespace Q1_QuizQuestion;

public class Question
{
    public string QuestionText { get; set; }
    public string[] Options { get; set; }
    public int CorrectOptionIndex { get; set; } // 1-based option index
    public int Marks { get; set; }

    public Question(string questionText, string[] options, int correctOptionIndex, int marks = 1)
    {
        QuestionText = questionText;
        Options = options;
        CorrectOptionIndex = correctOptionIndex;
        Marks = marks;
    }

    public void Display()
    {
        Console.WriteLine(QuestionText);
        for (int i = 0; i < Options.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {Options[i]}");
        }
    }

    public bool CheckAnswer(int userChoice)
    {
        return userChoice == CorrectOptionIndex;
    }
}
