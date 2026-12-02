using System;

namespace HortiBts.Shared.Dtos.Farmers;

public record FarmerDetailsByHFIDDto : FarmerDetailsFromAgriSocietyByUFIDDto
{
    public int? HfId { get; set; }       // hf_id
    public int? FdId { get; set; }       // fd_id
    public string? HouseNo { get; set; } // house_no
    public string? WardNo { get; set; }  // ward_no
}
