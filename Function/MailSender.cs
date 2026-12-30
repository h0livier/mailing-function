using System.Net.Mail;
using AzureExtensions.Functions.OpenApi;
using Function.Dto;
using Infrastructure.Interfaces;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resend;
using MailMessage = Infrastructure.Mailing.MailMessage;

namespace Function;

public class MailSender(ILogger<MailSender> logger, IMailer mailer)
{
    [Function("MailSender")]
    [OpenApiRequestBody(typeof(MailRequest))]
    [OpenApiResponse(201, Type = typeof(bool),  Description = "OK")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        var body = await req.ReadFromJsonAsync<MailRequest>();
        if (body is null)
            return new BadRequestObjectResult("Body manquant ou invalide");
        
        logger.LogInformation("Started MailSender Processing with template {0}", body.TemplateId);

        if (string.IsNullOrEmpty(body.To))
        {
            logger.LogInformation("No emails found");
            return new BadRequestObjectResult("No emails found");
        }

        var message = new MailMessage("contact@olivierhayot.be", body.To)
        {
            TemplateId = body.TemplateId,
            Variables = body.Variables ?? new Dictionary<string, object>()
        };
        
        var result = await mailer.Send(message);

        if (result.Success)
        {
            logger.LogInformation("Mail with id {0} sent successfully", result.EmailId);
        }
        else
        {
            logger.LogError("Mail sent failed");
        }

        return new OkObjectResult(result);
    }
}