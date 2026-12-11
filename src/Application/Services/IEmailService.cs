namespace Application.Services;

public interface IEmailService
{
    Task SendConfirmationEmailAsync(
        string userEmail,
        string organizationName,
        string confirmationLink
    );

    Task SendOrganizationWelcomeEmailAsync(
        string userEmail,
        string organizationName,
        string confirmationLink
    );

    Task SendUserWelcomeEmailAsync(
        string userEmail,
        string organizationName,
        string confirmationLink,
        string temporaryPassword
    );
}
