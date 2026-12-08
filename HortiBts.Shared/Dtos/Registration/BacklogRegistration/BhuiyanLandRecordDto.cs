using HortiBts.Shared.Models.Soil;

namespace HortiBts.Shared.Dtos.Registration.BacklogRegistration;

public record BhuiyanLandRecordDto
{
    public string? Status { get; set; }
    public string? OwnerName { get; set; }
    public string? FatherName { get; set; }
    public string? MobileNo { get; set; }
    public string? Address { get; set; }
    public string? VillageName { get; set; }
    public string? KhasraNo { get; set; }
    public decimal FarmSize { get; set; }
    public string? JodtDetails { get; set; }    
    public string? OwnerType { get; set; }
    public string? OwnerTypeCode { get; set; }
    public string? PatwariHalka { get; set; }
    public DateTime? BhuiyanLastUpdatedOn { get; set; }
}