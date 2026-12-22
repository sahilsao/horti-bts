namespace HortiBts.Shared.Dtos.Registration.NewRegistration;

public class ApplicationDetailDto
{
    public ApplicationBasicDto Basic { get; set; } = new();
    public ApplicationStatusDto Status { get; set; } = new();
    public List<ApplicationAddressDto> Addresses { get; set; } = [];
    public List<ApplicationBankDto> Banks { get; set; } = [];
    public List<ApplicationLandDto> Lands { get; set; } = [];
    public List<ApplicationSchemeDto> Schemes { get; set; } = [];
    public List<ApplicationCropDto> Crops { get; set; } = [];
    public List<ApplicationMachineryDto> Machinery { get; set; } = [];
}

public class ApplicationBasicDto
{
    public long ApplicationId { get; set; }
    public DateTime ApplicationDate { get; set; }
    public long UfId { get; set; }
    public string? FarmerNameEng { get; set; }
    public string? FarmerNameHi { get; set; }
    public string? Relation { get; set; }
    public string? FatherName { get; set; }
    public DateTime? Dob { get; set; }
    public string? Gender { get; set; }
    public string? MobileNo { get; set; }      // masked by the server
    public string? MobileNo1 { get; set; }     // masked by the server
    public string? AadhaarLast4 { get; set; }
    public int? Category { get; set; }
    public int? Subcategory { get; set; }
}

public class ApplicationStatusDto
{
    public int RheoStatus { get; set; }
    public string? RheoRemark { get; set; }
    public int DdhStatus { get; set; }
    public string? DdhRemark { get; set; }
}

public class ApplicationAddressDto
{
    public string? HouseNo { get; set; }
    public string? WardNo { get; set; }
    public string? Address { get; set; }
    public string? Pincode { get; set; }
    public string? VillageName { get; set; }
    public string? SubdistrictName { get; set; }
    public string? DistrictName { get; set; }
}

public class ApplicationBankDto
{
    public int? BankState { get; set; }
    public string? DistrictName { get; set; }
    public string? BankName { get; set; }
    public string? BranchName { get; set; }
    public string? IfscCode { get; set; }
    public string? AccountNoMasked { get; set; }
}

public class ApplicationLandDto
{
    public string? VillageName { get; set; }
    public string? OwnerName { get; set; }
    public string? FatherName { get; set; }
    public string? OwnerType { get; set; }
    public string? PatwariHalka { get; set; }
    public string? KhasraNo { get; set; }
    public decimal Area { get; set; }
}

public class ApplicationSchemeDto
{
    public string? VillageName { get; set; }
    public string? SchemeTypeName { get; set; }
    public string? SchemeName { get; set; }
    public string? ComponentName { get; set; }
    public string? KhasraNo { get; set; }
    public decimal Area { get; set; }
    public decimal Quantity { get; set; }
}

public class ApplicationCropDto
{
    public string? VillageName { get; set; }
    public string? KhasraNo { get; set; }
    public string? CropCategoryName { get; set; }
    public string? CropNameEn { get; set; }
    public string? CropNameHi { get; set; }
    public string? Variety { get; set; }
    public int? Season { get; set; }
    public decimal Area { get; set; }
}

public class ApplicationMachineryDto
{
    public string? VillageName { get; set; }
    public string? ItemNameEn { get; set; }
    public string? ItemNameHi { get; set; }
    public string? CategoryNameEn { get; set; }
    public string? CategoryNameHi { get; set; }
    public int Quantity { get; set; }
}

public class ApplicationDetailRequest
{
    public long? ApplicationId { get; set; }
    public string? AadhaarLast4 { get; set; }
}