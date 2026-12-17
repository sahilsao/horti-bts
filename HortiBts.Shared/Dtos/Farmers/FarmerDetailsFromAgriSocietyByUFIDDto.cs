namespace HortiBts.Shared.Dtos.Farmers
{
    public record FarmerDetailsFromAgriSocietyByUFIDDto
    {
        public int? FsId { get; set; }
        public int? UfId { get; set; }
        public string? Address { get; set; }
        public string? Pincode { get; set; }
        public string? BankState { get; set; }
        public string? BankDistrict { get; set; }
        public string? BankCode { get; set; }
        public string? BankName { get; set; }
        public string? BranchName { get; set; }
        public string? BranchCode { get; set; }
        public string? IfscCode { get; set; }
        public string? AccountNo { get; set; }
        public string? MembershipNo { get; set; }
        public int? BdId { get; set; } // 
        public int? Society { get; set; }
        public int? SocietyId { get; set; } // society_id
        public int? FinancialYear { get; set; }
        public int? VillageCode { get; set; }
        public string? VillageName { get; set; } // village_name
        public int? SubdistrictCode { get; set; }
        public string? SubdistrictName { get; set; } // subdistrict_name
        public int? DistrictCode { get; set; } // district_code
        public string? DistrictName { get; set; } // district_name
    }
}
