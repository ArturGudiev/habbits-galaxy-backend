namespace HabbitGalaxy.Api.Models;

public class Habbit
{
    public int Id { get; set; }

    public required string Description { get; set; }

    public int? DaysToCheck { get; set; }

    public ICollection<HabbitCheck> Checks { get; set; } = [];
}
