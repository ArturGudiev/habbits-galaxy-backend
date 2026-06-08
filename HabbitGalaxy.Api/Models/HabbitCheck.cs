namespace HabbitGalaxy.Api.Models;

public class HabbitCheck
{
    public Guid Id { get; set; }

    public int HabbitId { get; set; }

    public Habbit Habbit { get; set; } = null!;

    public bool IsSuccess { get; set; }

    public DateTimeOffset CheckTime { get; set; }
}
