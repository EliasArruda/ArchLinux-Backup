namespace Subscrify.Application.Common.Auth.Constants;

public class AuthMessage
{
    public const string ConflictEmail = "Email already exists";
    public const string EmailNotFound = "Email not found";
    public const string InvalidCredentials = "Invalid Credentials";
    public const string UserLockout = "Your access has been blocked, please try again later.";
    public const string EmailNotConfirmed = "Email not confirmed";
    public const string AccountCreatedSuccessfully = "Account Created Successfully";
    public const string LoginSuccess = "Login successful";
    public const string FieldRequired = "Required";
    public const string FieldsCorrectly = "Please fill in the fields correctly";
    public const string FieldEmailValid = "The field must be a valid email address.";
}
