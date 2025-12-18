namespace Backend3.Models;

public class QuizState
{
    public List<QuizQuestion> Questions { get; set; } = new();
    public List<int?> UserAnswers { get; set; } = new();
}

