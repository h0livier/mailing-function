namespace Function.Dto;

public class MailRequest
{
    public string To { get; set; } = default!;
    public string Subject { get; set; } = default!;
    public required string TemplateId { get; set; }
    public Dictionary<string, object>? Variables { get; set; }
}