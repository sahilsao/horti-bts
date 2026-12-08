using HortiBts.Shared.Models.Soil;

namespace HortiBts.Shared.Dtos.Registration.BacklogRegistration;

public class SaveLandRecordsRequest
{
    public int HfId { get; set; }
    public int UfId { get; set; }
    public int FdId { get; set; }
    public int FinancialYear { get; set; }
    public int VillageCode { get; set; }        // LGD code, as in the dropdown
    public string SearchedKhasraNo { get; set; } = "";
    public List<BhuiyanLandRecordDto> Records { get; set; } = [];
    public List<SoilDetailsDto> ApiRecords { get; set; } = [];
}

