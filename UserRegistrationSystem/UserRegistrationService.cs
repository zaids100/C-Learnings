using System.Text.RegularExpressions;
namespace UserRegistrationSystem;

public class UserRegistrationService
{
    private readonly HashSet<string> _usernames = new HashSet<string>();

    public void Register(string username, string email, string password)
    {
        ValidateUsername(username);
        ValidateEmail(email);
        ValidatePassword(password);

        _usernames.Add(username);
        Console.WriteLine($"User '{username}' registered successfully!");
    }

    private void ValidateUsername(string username)
    {
        if (_usernames.Contains(username))
            throw new DuplicateUsernameException(username);

        if (string.IsNullOrWhiteSpace(username))
            throw new RegistrationException("Username cannot be empty.");
    }

    private void ValidateEmail(string email)
    {

        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(email, pattern))
            throw new InvalidEmailException(email);
    }

    private void ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8 ||
            !Regex.IsMatch(password, "[A-Z]") ||
            !Regex.IsMatch(password, "[0-9]") ||
            !Regex.IsMatch(password, "[^a-zA-Z0-9]"))
        {
            throw new WeakPasswordException();
        }
    }
}