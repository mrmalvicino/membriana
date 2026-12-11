using Application.Services;
using Infrastructure.Dtos.Mailtrap;
using Infrastructure.Dtos.Settings;
using Microsoft.Extensions.Options;
using RestSharp;
using System.Text.Json;

namespace Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly MembrianaSettingsDto _membrianaSettings;
    private readonly MailtrapSettingsDto _mailtrapSettings;

    public EmailService(
        IOptions<MembrianaSettingsDto> membrianaSettings,
        IOptions<MailtrapSettingsDto> mailtrapSettings
    )
    {
        _membrianaSettings = membrianaSettings.Value;
        _mailtrapSettings = mailtrapSettings.Value;
    }

    public Task SendConfirmationEmailAsync(
        string userEmail,
        string organizationName,
        string confirmationLink
    )
    {
        var variables = new ConfirmationEmailTemplateVariables
        {
            HostingUrl = _membrianaSettings.HostingUrl,
            ConfirmationLink = confirmationLink,
            OrganizationName = organizationName
        };

        return SendTemplateEmailAsync(
            userEmail, _mailtrapSettings.EmailConfirmationTemplateUuid, variables
        );
    }

    public Task SendOrganizationWelcomeEmailAsync(
        string userEmail,
        string organizationName,
        string confirmationLink
    )
    {
        var variables = new OrganizationWelcomeEmailTemplateVariables
        {
            HostingUrl = _membrianaSettings.HostingUrl,
            ConfirmationLink = confirmationLink,
            OrganizationName = organizationName,
            ProductName = _membrianaSettings.ProductName
        };

        return SendTemplateEmailAsync(
            userEmail, _mailtrapSettings.WelcomeOrganizationTemplateUuid, variables
        );
    }

    public Task SendUserWelcomeEmailAsync(
        string userEmail,
        string organizationName,
        string confirmationLink,
        string temporaryPassword
    )
    {
        if (string.IsNullOrWhiteSpace(temporaryPassword))
        {
            throw new ArgumentException(
                "La bienvenida de usuarios requiere una contraseña temporal.",
                nameof(temporaryPassword)
            );
        }

        var variables = new UserWelcomeEmailTemplateVariables
        {
            HostingUrl = _membrianaSettings.HostingUrl,
            ConfirmationLink = confirmationLink,
            OrganizationName = organizationName,
            TemporaryPassword = temporaryPassword
        };

        return SendTemplateEmailAsync(
            userEmail, _mailtrapSettings.WelcomeUserTemplateUuid, variables
        );
    }

    private async Task SendTemplateEmailAsync<TVariables>(
        string recipientEmail,
        string templateUuid,
        TVariables templateVariables
    )
    {
        if (string.IsNullOrWhiteSpace(templateUuid))
        {
            throw new InvalidOperationException(
                "No se configuró el UUID de la plantilla de Mailtrap para este correo."
            );
        }

        using var httpClient = new RestClient(_mailtrapSettings.ApiUrl);
        var request = new RestRequest();

        request.AddHeader("Authorization", $"Bearer {_mailtrapSettings.ApiToken}");
        request.AddHeader("Content-Type", "application/json");

        var emailRequest = new EmailRequest<TVariables>
        {
            From = new Sender
            {
                EmailAddress = _membrianaSettings.MailingEmail,
                Name = _membrianaSettings.ProductName
            },
            To = new List<Recipient>
            {
                new Recipient
                {
                    EmailAddress = recipientEmail
                }
            },
            TemplateUuid = templateUuid,
            TemplateVariables = templateVariables
        };

        var options = new JsonSerializerOptions
        {
            WriteIndented = false,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition =
                System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        string jsonParameters = JsonSerializer.Serialize(emailRequest, options);
        request.AddParameter("application/json", jsonParameters, ParameterType.RequestBody);

        var response = await httpClient.PostAsync(request);

        if (response is null)
        {
            throw new HttpRequestException("La API de Mailtrap no devolvió ninguna Response.");
        }

        if (!response.IsSuccessful)
        {
            throw new HttpRequestException(
                $"La solicitud a Mailtrap falló con código de estado {(int)response.StatusCode}."
            );
        }
    }
}
