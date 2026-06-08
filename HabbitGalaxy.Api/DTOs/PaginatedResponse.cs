namespace HabbitGalaxy.Api.DTOs;

public class PaginatedResponse<T>
{
    public int Count { get; set; }

    public required IReadOnlyList<T> Items { get; set; }
}
