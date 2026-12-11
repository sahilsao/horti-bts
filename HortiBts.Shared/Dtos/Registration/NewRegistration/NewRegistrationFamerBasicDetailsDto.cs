using System;

namespace HortiBts.Shared.Dtos.Registration.NewRegistration;

// What the dialog works with, whichever portal it came from
public record PublicFarmerBasic
{
    public string DataSource { get; init; } = "HORTI";   // "RGKNY" or "HORTI"
    public int? UfId { get; init; }
    public int? HfId { get; init; }
    public string? NameEng { get; init; }
    public string? NameHi { get; init; }
    public string? Relation { get; init; }               // F / M / H
    public string? FatherName { get; init; }
    public string? MobileNo { get; init; }
    public string? MobileNo1 { get; init; }
    public DateTime? Dob { get; init; }
    public string? Gender { get; init; }
    public int? Category { get; init; }
    public int? Subcategory { get; init; }
    public string? MembershipNo { get; init; }
}

public record PublicAddressOption
{
    public int? FdId { get; init; }
    public int? FsId { get; init; }
    public string? VillageName { get; init; }
    public int? VillageCode { get; init; }
    public int? DistrictCode { get; init; }
    public int? SubdistrictCode { get; init; }
    public string? HouseNo { get; init; }
    public string? WardNo { get; init; }
    public string? Address { get; init; }
    public string? Pincode { get; init; }
    public int? BankState { get; init; }                 // 22 or 2
    public int? BankDistrict { get; init; }
    public int? BankCode { get; init; }
    public int? BranchCode { get; init; }
    public string? BankName { get; init; }
    public string? BranchName { get; init; }
    public string? IfscCode { get; init; }
    public string? AccountNo { get; init; }
    public string? MembershipNo { get; init; }
    public string? FarmerCode { get; init; }

}

public record PublicFarmerSelection(PublicFarmerBasic Basic, PublicAddressOption? Address);  // Address null = "enter my own"