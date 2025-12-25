namespace ChatApp.Application.Common;

public record PaginationQuery(
    DateTime? Cursor,
    Guid? MessageId,
    PaginationDirection Direction = PaginationDirection.Older,
    int Limit = 10
    );

public enum PaginationDirection
{
    Older = 0, 
    Newer = 1,
}