namespace SBS.Application.Responses;

public record CommandResponse<T>(T Value, bool IsReplay);
