namespace HortiBts.Shared.Dtos.Registration.NewRegistration;

public record BhuiyanLandRecordDto
{
    public string? Status { get; set; }
    public string? OwnerName { get; set; }
    public string? FatherName { get; set; }
    public string? MobileNo { get; set; }
    public string? Address { get; set; }
    public int? VillageCode { get; set; }
    public string? VillageName { get; set; }
    public string? KhasraNo { get; set; }
    public decimal FarmSize { get; set; }
    public string? JodtDetails { get; set; }
    public string? OwnerType { get; set; }
    public string? OwnerTypeCode { get; set; }
    public string? PatwariHalka { get; set; }
    public string? SinchitArea { get; set; }
    public string? ASinchitArea { get; set; }
    public string? LoanBook { get; set; }
    public string? Irrigation_RainFed { get; set; }
    public string? Kafiyat { get; set; }    
    public DateTime? BhuiyanLastUpdatedOn { get; set; }
    public string? ID_MasterKey_Khasra { get; set; }
    public bool IsValid { get; set; }
}