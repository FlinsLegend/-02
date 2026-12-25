namespace test;

public class ValidationResult
{
    public string RuleName { get; }
    public string ErrorMessage { get; }

    public ValidationResult(string ruleName, string errorMessage)
    {
        RuleName = ruleName;
        ErrorMessage = errorMessage;
    }

    public override string ToString() => $"[{RuleName}] {ErrorMessage}";
}
