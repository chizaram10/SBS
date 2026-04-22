namespace SBS.Application.Interfaces;

public record CommandResult<T>(T Value, bool IsReplay);
