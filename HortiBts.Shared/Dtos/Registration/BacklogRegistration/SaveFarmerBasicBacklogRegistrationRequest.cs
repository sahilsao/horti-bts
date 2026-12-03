using System;

namespace HortiBts.Shared.Dtos.Registration.BacklogRegistration;

public record SaveFarmerBasicBacklogRegistrationRequest
{
    public int? HfId { get; set; }
    public int? UfId { get; set; }
    public int? FsId { get; set; }
    public int? FdId { get; set; }

    public int FinancialYear { get; set; }
    public string DataSource { get; set; } = "HORTI";

    public string AadharNumber { get; set; } = "";
    public string FarmerNameEng { get; set; } = "";
    public string FarmerNameHi { get; set; } = "";
    public string Relation { get; set; } = "";
    public string FatherName { get; set; } = "";
    public DateTime Dob { get; set; }
    public string Gender { get; set; } = "";
    public int Category { get; set; }
    public int? Subcategory { get; set; }
    public string MembershipNo { get; set; } = "NA";

    public int DistrictCode { get; set; }
    public int SubdistrictCode { get; set; }
    public int VillageCode { get; set; }
    public string HouseNo { get; set; } = "";
    public string WardNo { get; set; } = "";
    public string Address { get; set; } = "";
    public string Pincode { get; set; } = "";
    public string MobileNo { get; set; } = "";
    public string? MobileNo1 { get; set; }

    public string BankState { get; set; } = "22";
    public int BankDistrict { get; set; }
    public int BankCode { get; set; }
    public int BranchCode { get; set; }
    public string IfscCode { get; set; } = "";
    public string AccountNo { get; set; } = "";
}

public record SaveFarmerBasicBacklogRegistrationResponse(int HfId, int UfId, int FdId, int? BdId);
