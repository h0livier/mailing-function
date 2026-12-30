using Infrastructure.Mailing;

namespace Infrastructure.Interfaces;

public interface IMailer
{
    public Task<MailResponse> Send(MailMessage message);
}