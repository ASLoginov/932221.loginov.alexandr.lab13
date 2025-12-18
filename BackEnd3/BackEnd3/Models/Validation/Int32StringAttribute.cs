using System.ComponentModel.DataAnnotations;

namespace Backend3.Models.Validation;

public class Int32StringAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        var s = value as string;
        if (string.IsNullOrWhiteSpace(s)) return false;
        return int.TryParse(s.Trim(), out _);
    }
}

