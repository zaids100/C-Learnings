namespace UserRegistrationSystem;
public class InvalidEmailException : RegistrationException
{
    public InvalidEmailException(string email)
        : base($"The email '{email}' is invalid.") { }
}