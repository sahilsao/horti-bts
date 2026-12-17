namespace HortiBts.Shared.Dtos.Registration.NewRegistration;

public class BeneficiaryHistoryCheckDto
{
    public int EquipmentId { get; set; } // equipment_id
    public int HfId { get; set; } // hf_id
    public int FdId { get; set; } // fd_id
    public int? UfId { get; set; } // uf_id
    public int VillageCode { get; set; } // village_code
    public string? SchemeName { get; set; } // scheme_name
    public string? Cname { get; set; } // cname
    public string? BenefitNameHi { get; set; } // benefit_name_hi
    public string? AttachedKhasra { get; set; } // khasra_no
    public string? SearchKhasra { get; set; } // khasra_no
    public string? FinancialYear { get; set; } // financial_year

}
