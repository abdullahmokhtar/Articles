using Auth.Domain.Users;
using Auth.Domain.Users.Events;
using Blocks.AspNetCore.Extensions;
using EmailService.Contract;
using FastEndpoints;
using Flurl;
using Microsoft.Extensions.Options;

namespace Auth.API.Features.CreateUser;

public class SendConfirmationEmailOnUserCreatedHandler(IEmailService emailService, IHttpContextAccessor httpContextAccessor, IOptions<EmailOptions> emailOptions) : IEventHandler<UserCreated>
{
    public async Task HandleAsync(UserCreated eventModel, CancellationToken ct)
    {
        var url = httpContextAccessor.HttpContext?.Request.BaseUrl()
            .AppendPathSegment("password")
            .SetQueryParams(new { eventModel.ResetPasswordToken });

        var emailMessage = BuildConfirmationEmail(eventModel.User, url, emailOptions.Value.EmailFromAddress);
        await emailService.SendEmailAsync(emailMessage, ct);
    }

    private EmailMessage BuildConfirmationEmail(User user, string resetLink, string fromEmailAddress)
    {
        const string ConfirmationEmail =
            "Dear {0}, <br/>An account has been created for you.<br/>Please set your password using the following URL: <br/>{1}";

        return new EmailMessage(
            "Your Account Has Been Created - Set Your Password",
            new Content(ContentType.HTML, string.Format(ConfirmationEmail, user.FullName, resetLink)),
            new EmailAddress("Articles", fromEmailAddress),
            [new EmailAddress(user.FullName, user.Email!)]
            );
    }
}
