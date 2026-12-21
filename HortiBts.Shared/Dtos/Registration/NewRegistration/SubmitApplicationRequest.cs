namespace HortiBts.Shared.Dtos.Registration.NewRegistration;

public class SubmitApplicationRequest
{
    // captcha: use whatever your login captcha sends (rename or replace these two)
    public string CaptchaId { get; set; } = "";
    public string CaptchaText { get; set; } = "";

    public string AadhaarNo { get; set; } = "";
    public bool AadhaarConsent { get; set; }
    public string DataSource { get; set; } = "HORTI";
    public int? UfId { get; set; }
    public int? HfId { get; set; }
    public int? FdId { get; set; }
    public int? FsId { get; set; }
    public string? MembershipNo { get; set; }

    public string FarmerNameEng { get; set; } = "";
    public string? FarmerNameHi { get; set; }
    public string Relation { get; set; } = "";      // F / M / H
    public string FatherName { get; set; } = "";
    public DateTime? Dob { get; set; }
    public string? Gender { get; set; }
    public int CategoryId { get; set; }
    public int? SubCategoryId { get; set; }

    public int DistrictCode { get; set; }
    public int SubDistrictCode { get; set; }
    public int VillageCode { get; set; }
    public string HouseNo { get; set; } = "";
    public string WardNo { get; set; } = "";
    public string Address { get; set; } = "";
    public string PinCode { get; set; } = "";
    public string PrimaryMobile { get; set; } = "";
    public string? SecondaryMobile { get; set; }

    public string IfscCode { get; set; } = "";
    public string AccountNo { get; set; } = "";
    public string? BankState { get; set; }
    public int BankDistrict { get; set; }
    public int BankCode { get; set; }
    public int BranchCode { get; set; }

    public int FinancialYearId { get; set; }

    public List<LandKey> Lands { get; set; } = [];
    public SubmitSchemeDto Scheme { get; set; } = new();
    public List<SubmitMachineryDto> Machinery { get; set; } = [];
    public List<SubmitCropDto> Crops { get; set; } = [];
}

public class LandKey
{
    public int VillageCode { get; set; }
    public string KhasraNo { get; set; } = "";
    public string MasterKey { get; set; } = "";
}

public class SubmitSchemeDto
{
    public int VillageCode { get; set; }
    public int SchemeTypeId { get; set; }
    public int SchemeId { get; set; }
    public int ComponentId { get; set; }
    public int? ComponentTypeId { get; set; }
    public int? SubComponentId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Area { get; set; }
    public List<string> KhasraNos { get; set; } = [];
}

public class SubmitMachineryDto
{
    public int VillageCode { get; set; }
    public int MachineryId { get; set; }
    public int MachineryCategory { get; set; }
    public int Quantity { get; set; }
}

public class SubmitCropDto
{
    public int VillageCode { get; set; }
    public string KhasraNo { get; set; } = "";
    public int CropSeason { get; set; }
    public int CropCode { get; set; }
    public int CropCategory { get; set; }
    public string Variety { get; set; } = "";
    public decimal Area { get; set; }
    public bool IsJoint { get; set; }
    public bool IsSeed { get; set; }
}

public class SubmitApplicationResult
{
    public long UfId { get; set; }
    public string ApplicationId { get; set; } = "";
}