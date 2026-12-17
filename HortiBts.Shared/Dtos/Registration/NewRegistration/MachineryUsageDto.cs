using HortiBts.Shared.Dtos.Machinery;

namespace HortiBts.Shared.Dtos.Registration.NewRegistration;

public class MachineryUsageDto
{
    public int? FinYear { get; set; }
    public int? VillageCode { get; set; }
    public int? ItemCode { get; set; }
    public int? CategoryCode { get; set; }
    public int? Count { get; set; }
    public List<MachineryCategoryDto> Categories { get; set; } = [];
}
