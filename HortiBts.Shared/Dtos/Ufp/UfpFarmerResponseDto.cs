using System;
using System.Text.Json.Serialization;

namespace HortiBts.Shared.Dtos.Ufp;

public record UfpFarmerResponseDto
{
    [JsonPropertyName("error")]
    public string? Error { get; set; }

    [JsonPropertyName("data")]
    public List<UfpFarmerDto> Data { get; set; } = [];
}
