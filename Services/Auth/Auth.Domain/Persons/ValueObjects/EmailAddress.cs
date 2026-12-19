using Blocks.Core;
using Blocks.Domain.ValueObjects;
using System.Net.Mail;

namespace Auth.Domain.Persons.ValueObjects;

public class EmailAddress : StringValueObject
{
    public EmailAddress(string value) : base(value)
    {
        NormailzedEmail = value.ToLowerInvariant();
    }

    public string NormailzedEmail { get; set; }

    public static EmailAddress Create(string value)
    {
        Guard.ThrowIfNullOrWhitespace(value);
        Guard.ThrowIfFalse(IsValidEmail(value), "Invalid email address format.");
        return new EmailAddress(value);
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    public override int GetHashCode()
        => NormailzedEmail.GetHashCode();

    public static implicit operator EmailAddress(string email) => Create(email);

    public static implicit operator string(EmailAddress emailAddress) => emailAddress.Value;
}
