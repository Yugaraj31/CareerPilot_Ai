using System.ComponentModel.DataAnnotations;

namespace CareerPilot.Application.DTOs;

public sealed record AIPingRequestDto(
    [Required]
    [MaxLength(500)]
    string Prompt);

public sealed record AIPingResponseDto(
    string Provider,
    string Model,
    string Response,
    DateTime TimestampUtc);