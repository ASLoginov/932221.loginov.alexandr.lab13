namespace Backend3.Models;

public class QuizQuestion
{
    public int A { get; set; }
    public int B { get; set; }
    public char Op { get; set; }

    public int CorrectAnswer => Op == '+' ? A + B : A - B;

    public override string ToString() => $"{A} {Op} {B} =";
}
