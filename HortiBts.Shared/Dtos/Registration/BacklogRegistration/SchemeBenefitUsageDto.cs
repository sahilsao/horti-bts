using System;
using HortiBts.Shared.Dtos.Benefits;
using HortiBts.Shared.Dtos.Components;
using HortiBts.Shared.Dtos.Schemes;

namespace HortiBts.Shared.Dtos.Registration.BacklogRegistration;

public class SchemeBenefitUsageDto
{
    public int? FinYear { get; set; }
    public int? VillageCode { get; set; }
    public int? SchemeTypeId { get; set; }
    public int? SchemeId { get; set; }
    public int? ComponentId { get; set; }
    public int? BenefitTypeId { get; set; }
    public IEnumerable<int> BenefitIds { get; set; } = new HashSet<int>();
    public int? UnitId { get; set; }
    public IEnumerable<string> KhasraNos { get; set; } = new HashSet<string>();
    public decimal? Quantity { get; set; }
    public decimal? Rakba { get; set; }
    public decimal? Cash { get; set; }

    // per-row dependent lists
    public List<SchemeDto> Schemes { get; set; } = [];
    public List<ComponentDto> Components { get; set; } = [];
    public List<BenefitsDto> Benefits { get; set; } = [];

    public bool QuantityRequired => UnitId is 3 or 4 or 6 or 2;
    public bool RakbaRequired => UnitId is 1 or 8 or 9;
    public bool CashRequired => UnitId is not null;
}
