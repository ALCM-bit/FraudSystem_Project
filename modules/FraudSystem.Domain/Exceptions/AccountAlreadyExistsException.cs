namespace FraudSystem.Domain.Exceptions;

public class AccountAlreadyExistsException: DomainException
{
    public AccountAlreadyExistsException(string message) : base(message)
    {
        
    }
}