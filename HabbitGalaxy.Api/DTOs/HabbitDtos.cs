using System.ComponentModel.DataAnnotations;

namespace HabbitGalaxy.Api.DTOs;

public record HabbitDto(int Id, string Description, int? DaysToCheck);

public class CreateHabbitRequest
{
    [Required]
    [MaxLength(500)]
    public required string Description { get; set; }

    public int? DaysToCheck { get; set; }
}

public class UpdateHabbitRequest
{
    [MaxLength(500)]
    public string? Description { get; set; }

    public int? DaysToCheck { get; set; }
}
