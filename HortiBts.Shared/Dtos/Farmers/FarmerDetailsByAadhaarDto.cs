namespace HortiBts.Shared.Dtos.Farmers
{
    public record FarmerDetailsByAadhaarDto
    {
        public string? Category { get; set; } // category
        public string? Subcategory { get; set; } // subcategory
        public string? MembershipNo { get; set; } // membership_no
        public DateTime? Dob { get; set; } // dob
        public long AadharNumber { get; set; } // aadhar_number
        public int HfId { get; set; } // hf_id
        public int? UfId { get; set; } // uf_id
        public string? PoFarmercode { get; set; } // po_farmercode
        public string? FarmerNameEng { get; set; } // farmer_name_eng
        public string? FarmerNameHi { get; set; } // farmer_name_hi
        public string? Relation { get; set; } // relation
        public string? FatherName { get; set; } // father_name
        public string? Gender { get; set; } // gender
        public string? MobileNo { get; set; } // mobile_no
        public string? DataSource { get; set; } // data_source
    }
}
