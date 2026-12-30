using Infrastructure.Interfaces;
using Resend;

namespace Infrastructure.Mailing;

public class Mailer(IResend resend) : IMailer
{
    public async Task<MailResponse> Send(MailMessage message)
    {
        var resendMessage = new EmailMessage
        {
            From = message.From?.Address ?? "contact@olivierhayot.be",
            Template =  new EmailMessageTemplate()
            {
                TemplateId = message.TemplateId,
                Variables = message.Variables,
            }
        };

        foreach (var to in message.To)
        {
            resendMessage.To.Add(to.Address);
        }
        
        var result = await resend.EmailSendAsync( resendMessage );
        return new MailResponse(result.Content, result.Success);
    }
}