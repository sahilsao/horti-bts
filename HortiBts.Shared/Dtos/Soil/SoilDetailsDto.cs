namespace HortiBts.Shared.Dtos.Soil;

public class SoilDetailsDto
{
    public string? Sampledate { get; set; }
    public string? OwnerName { get; set; }
    public string? farmerNameLocal { get; set; }
    public string? FatherName { get; set; }
    public string? FatherNameLocal { get; set; }
    public string? Gender { get; set; }
    public string? AadhaarNo { get; set; }
    public string? MobileNo { get; set; }
    public string? Address { get; set; }
    public string? AddressLocal { get; set; }
    public string? Khasra_No { get; set; }
    public string? Basra_No { get; set; }
    public string? DagNO { get; set; }
    public string? LongitudeNew { get; set; }
    public string? LontitudeNew { get; set; }
    public string? FarmSize { get; set; }
    public string? Irrigation_RainFed { get; set; }
    public string? StateCode { get; set; }
    public string? Distname { get; set; }
    public string? Distcode { get; set; }
    public string? Tehsilname { get; set; }
    public string? Tehsilcode { get; set; }
    public string? BlockName { get; set; }
    public string? BlockCode { get; set; }
    public string? VillageName { get; set; }
    public string? VillageNo { get; set; }
    public string? Status { get; set; }
    public string? VillageCensus { get; set; }
    public string? PatwariHalka { get; set; }
    public string? SinchitArea { get; set; }
    public string? ASinchitArea { get; set; }
    public string? IrrigationSorce_GovtWell { get; set; }
    public string? IrrigationSorce_PvtWell { get; set; }
    public string? IrrigationSorce_GovtCanal { get; set; }
    public string? IrrigationSorce_PvtCanal { get; set; }
    public string? IrrigationSorce_GovtPond { get; set; }
    public string? IrrigationSorce_PvtPond { get; set; }
    public string? IrrigationSorce_GovtPumpDiesel { get; set; }
    public string? IrrigationSorce_PvtPumpDiesel { get; set; }
    public string? IrrigationSorce_GovtPumpElectric { get; set; }
    public string? IrrigationSorce_PvtPumpElectric { get; set; }
    public string? IrrigationSorce_GovtOther { get; set; }
    public string? IrrigationSorce_PvtOther { get; set; }
    public string? IrrigationSorce_GovtTubWell { get; set; }
    public string? IrrigationSorce_PvtTubWell { get; set; }
    public string? loanbook { get; set; }
    public string? familydetails { get; set; }
    public string? jodtId { get; set; }
    public string? jodtDetails { get; set; }
    public string? OwnerType { get; set; }
    public string? OwnerTypeCode { get; set; }
    public string? LastUpdatedOn { get; set; }
    public string? MutationReason { get; set; }
    public string? MutationReasonId { get; set; }
    public string? VillageID { get; set; }
    public string? ID_MasterKey_Khasra { get; set; }
    public string? SubCropCode { get; set; }
    public string? SubCropName { get; set; }
    public string? SubCropArea { get; set; }
    public string? CropYear { get; set; }
    public string? CropSeason { get; set; }
    public string? UpdateDate { get; set; }
    public string? kafiyat { get; set; }
    public bool isValid { get; set; }

}

public sealed class GirdawariSearchParam
{
    public int Village_Code { get; set; }
    public string Khasra_No { get; set; } = string.Empty;
    public int Financial_Year { get; set; }
}
