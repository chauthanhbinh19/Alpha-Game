
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public static class ValidationHelper
{
    public static bool Validate<T>(
        T model,
        out List<string> errors)
    {
        errors = new List<string>();

        if (model == null)
        {
            errors.Add("Dữ liệu không được để trống.");
            return false;
        }

        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(
            model,
            context,
            results,
            true
        );

        foreach (var result in results)
        {
            errors.Add(result.ErrorMessage);
        }

        return isValid;
    }
    public static string GetErrorMessage(List<string> errors)
    {
        return string.Join("\n", errors);
    }
}
