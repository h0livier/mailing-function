namespace Infrastructure.Mailing;

public class MailMessage(string from, string to) : System.Net.Mail.MailMessage(from, to)
{
    public required string TemplateId { get; set; }
    public required Dictionary<string, object> Variables { get; set; }
}