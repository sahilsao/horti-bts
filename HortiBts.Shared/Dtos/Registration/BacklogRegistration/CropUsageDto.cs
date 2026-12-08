using System;
using HortiBts.Shared.Dtos.Crop;

namespace HortiBts.Shared.Dtos.Registration.BacklogRegistration;

public class CropUsageDto
{
    public int? FinYear { get; set; }
    public int? VillageCode { get; set; }
    public int? Season { get; set; }
    public string? KhasraNo { get; set; }
    public int? CategoryCode { get; set; }
    public int? CropCode { get; set; }
    public string? Variety { get; set; }
    public decimal? Area { get; set; }
    public bool IsJoint { get; set; }
    public bool IsSeed { get; set; }

    public List<CropDto> Crops { get; set; } = [];
}
