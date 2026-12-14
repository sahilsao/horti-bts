using System;
using System.Text.Json.Serialization;

namespace HortiBts.Shared.Dtos.Ufp;

public record UfpFarmerDetailsByAadhaarDto
{
    [JsonPropertyName("aadhar_number")]
    public string? AadhaarNumber { get; set; }

    [JsonPropertyName("farmer_name_aadhar")]
    public string? FarmerNameAadhaar { get; set; }

    [JsonPropertyName("farmer_name_hi")]
    public string? FarmerNameHi { get; set; }

    [JsonPropertyName("relation")]
    public string? Relation { get; set; }

    [JsonPropertyName("father_name")]
    public string? FatherName { get; set; }

    [JsonPropertyName("dob")]
    public DateTime? Dob { get; set; }

    [JsonPropertyName("category")]
    public int? Category { get; set; }

    [JsonPropertyName("subcaste_code")]
    public int? SubcasteCode { get; set; }

    [JsonPropertyName("gender")]
    public string? Gender { get; set; }

    [JsonPropertyName("mobile_no")]
    public string? MobileNo { get; set; }

    [JsonPropertyName("membership_no")]
    public string? MembershipNo { get; set; }

    [JsonPropertyName("pincode")]
    public int? Pincode { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("account_no")]
    public string? AccountNo { get; set; }

    [JsonPropertyName("caccount_no")]
    public string? CaccountNo { get; set; }

    [JsonPropertyName("uf_id")]
    public long? UfId { get; set; }

    [JsonPropertyName("fs_id")]
    public long? FsId { get; set; }

    [JsonPropertyName("bank_code")]
    public int? BankCode { get; set; }

    [JsonPropertyName("bank_district")]
    public int? BankDistrict { get; set; }

    [JsonPropertyName("branch_code")]
    public int? BranchCode { get; set; }

    [JsonPropertyName("village_code")]
    public int? VillageCode { get; set; }

    [JsonPropertyName("district")]
    public int? District { get; set; }

    [JsonPropertyName("tehsil_id")]
    public string? TehsilId { get; set; }

    [JsonPropertyName("ifsc_code")]
    public string? IfscCode { get; set; }

    [JsonPropertyName("bank_name")]
    public string? BankName { get; set; }

    [JsonPropertyName("branch_name")]
    public string? BranchName { get; set; }

    [JsonPropertyName("bank_district_name")]
    public string? BankDistrictName { get; set; }

    [JsonPropertyName("society_id")]
    public int? SocietyId { get; set; }

    [JsonPropertyName("society_name")]
    public string? SocietyName { get; set; }

    [JsonPropertyName("farmer_code")]
    public string? FarmerCode { get; set; }

    [JsonPropertyName("dtstamp")]
    public DateTime? Dtstamp { get; set; }

    [JsonPropertyName("villcdname")]
    public string? Villcdname { get; set; }

    [JsonPropertyName("tehcdname")]
    public string? Tehcdname { get; set; }

    [JsonPropertyName("cdname")]
    public string? Cdname { get; set; }

    [JsonPropertyName("halka")]
    public string? Halka { get; set; }

    [JsonPropertyName("caste_name")]
    public string? CasteName { get; set; }

    [JsonPropertyName("district_code")]
    public int? DistrictCode { get; set; }

    [JsonPropertyName("subdistrict_code")]
    public int? SubdistrictCode { get; set; }

}
