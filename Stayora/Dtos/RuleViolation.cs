namespace Stayora.Dtos;

public record RuleViolation(string Field, string MessageKey, object[] Args)
{
    public static RuleViolation Of(string field, string messageKey, params object[] args) => new(field, messageKey, args);
}