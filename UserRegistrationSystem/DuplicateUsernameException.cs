namespace UserRegistrationSystem;
public class DuplicateUsernameException : RegistrationException
{
    public DuplicateUsernameException(string username)
        : base($"The username '{username}' is already taken.") { }
}