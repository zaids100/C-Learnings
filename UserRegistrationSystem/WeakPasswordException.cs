namespace UserRegistrationSystem;
public class WeakPasswordException : RegistrationException
{
    public WeakPasswordException()
        : base("The password provided is too weak. It must contain at least 8 characters, one uppercase letter, one digit, and one special character.") { }
}