using System.ComponentModel.DataAnnotations;
using Backend3.Models.Validation;

namespace Backend3.Models;

public class QuizStepVm
{
    public int Index { get; set; }
    public string Prompt { get; set; } = "";

    [Int32String(ErrorMessage = "Enter an integer number.")]
    public string Answer { get; set; } = "";
}


