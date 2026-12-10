using System;

namespace HortiBts.Shared.Dtos.Ufp;

public record UfpAadhaarRequestDto
{
    public string AadhaarNo { get; set; } = string.Empty;
}