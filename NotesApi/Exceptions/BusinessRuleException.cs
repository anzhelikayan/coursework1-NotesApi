namespace NotesApi.Exceptions;

public sealed class BusinessRuleException : ApiException
{
    public BusinessRuleException(string message) : base(message, "business_rule_violation", StatusCodes.Status400BadRequest)
    {
    }
}
