using System;

namespace HortiBts.Shared.Dtos.Bank;
public class BankBranchDto
{
    public int? BranchCode { get; set; } // branch_code
    public int? BankCode { get; set; } // bank_code
    public int? BankCodeFood { get; set; } // bank_code_food
    public string? BankName { get; set; } // bank_name
    public int? BranchCodeFood { get; set; } // branch_code_food
    public string? BranchNameFood { get; set; } // branch_name_food
    public string? BranchName { get; set; } // branch_name
    public string? IfscCode { get; set; } // ifsc_code
    public string? DistrictCode { get; set; } // district_code
    public string? DistrictName { get; set; } // district_name
    public string? MergeFlag { get; set; } // merge_flag
    public string? MergeBankCode { get; set; } // merge_bank_code
}

