namespace Infrastructure.Mailing;

public record MailResponse(Guid EmailId, bool Success);