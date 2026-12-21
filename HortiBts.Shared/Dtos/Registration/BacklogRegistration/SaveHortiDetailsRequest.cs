namespace HortiBts.Shared.Dtos.Registration.BacklogRegistration;

public record SaveHortiDetailsRequest
{
    public int HfId { get; set; }
    public int UfId { get; set; }
    public int FdId { get; set; }
    public int? FsId { get; set; }
    public List<MachineryEntry> Machinery { get; set; } = [];
    public List<SchemeEntry> Schemes { get; set; } = [];
    public List<CropEntry> Crops { get; set; } = [];
}

public record MachineryEntry
{
    public int VillageCode { get; set; }
    public int FinYear { get; set; }
    public int MachineryId { get; set; }
    public int Quantity { get; set; }
    public int MachineryCategory { get; set; }
}

public record SchemeEntry
{
    public int VillageCode { get; set; }
    public int FinYear { get; set; }
    public int SchemeType { get; set; }
    public int SchemeId { get; set; }
    public int ComponentId { get; set; }
    public int ComponentTypeId { get; set; }
    public int SubComponentId { get; set; }
    public int BenefitType { get; set; }
    public int Unit { get; set; }
    public List<int> Benefits { get; set; } = [];
    public List<string> Khasras { get; set; } = [];
    public decimal? Quantity { get; set; }
    public decimal? Area { get; set; }
    public decimal? Cash { get; set; }
}

public record CropEntry
{
    public int VillageCode { get; set; }
    public int FinYear { get; set; }
    public int Season { get; set; }
    public string KhasraNo { get; set; } = "";
    public int CropCategory { get; set; }
    public int CropCode { get; set; }
    public string Variety { get; set; } = "";
    public decimal Area { get; set; }
    public bool IsJoin { get; set; }
    public bool IsSeed { get; set; }
}
