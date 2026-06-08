using System.ComponentModel.DataAnnotations;

namespace HabbitGalaxy.Api.DTOs;

public record HabbitCheckDto(
    Guid Id,
    int HabbitId,
    bool IsSuccess,
    DateTimeOffset CheckTime);

public class CreateHabbitCheckRequest
{
    [Required]
    public int HabbitId { get; set; }

    [Required]
    public bool IsSuccess { get; set; }

    [Required]
    public DateTimeOffset CheckTime { get; set; }
}
