using System.Globalization;
using HortiBts.Api.Services.Soil;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.NewRegistration;
using HortiBts.Shared.Dtos.Soil;

namespace HortiBts.Api.Services.Land;

public class VerifiedLandRow
{
    public int VillageCode { get; set; }
    public string KhasraNo { get; set; } = "";
    public string SearchedKhasraNo { get; set; } = "";
    public string? OwnerName { get; set; }
    public string? FatherName { get; set; }
    public decimal FarmSize { get; set; }
    public string? PatwariHalka { get; set; }
    public string? BasraNo { get; set; }
    public string? OwnerType { get; set; }
    public DateTime? BhuiyanLastUpdatedOn { get; set; }
    public int SinchitAsinchit { get; set; }
    public int SichaiId { get; set; }
    public string BookletNo { get; set; } = "";
    public bool IsJoint { get; set; }
}

public record VerifiedLand(List<VerifiedLandRow> Rows, List<SoilDetailsDto> Raw);

public interface ILandVerificationService
{
    Task<Result<VerifiedLand>> GetVerifiedLandAsync(IEnumerable<LandKey> keys, CancellationToken ct);
}

public sealed class LandVerificationService(ISoilDetailsService soil) : ILandVerificationService
{
    public async Task<Result<VerifiedLand>> GetVerifiedLandAsync(IEnumerable<LandKey> keys, CancellationToken ct)
    {
        var rows = new List<VerifiedLandRow>();
        var raw = new List<SoilDetailsDto>();

        foreach (var k in keys.DistinctBy(x => (x.VillageCode, x.KhasraNo, x.MasterKey)))
        {
            var searched = k.KhasraNo.Replace('-', '/');
            var res = await soil.GetSoilDetailsAsync(k.VillageCode.ToString(), searched, ct);
            if (!res.IsSuccess)
                return Result<VerifiedLand>.Failure("Land record service is not available, please try later.");

            var data = res.Data ?? [];
            raw.AddRange(data);

            var s = data.FirstOrDefault(x => (x.ID_MasterKey_Khasra ?? "") == k.MasterKey);
            if (s is null || !s.isValid ||
                !decimal.TryParse(s.FarmSize, NumberStyles.Any, CultureInfo.InvariantCulture, out var area) || area <= 0)
                return Result<VerifiedLand>.Failure($"Khasra {k.KhasraNo} could not be verified.");

            rows.Add(new VerifiedLandRow
            {
                VillageCode = k.VillageCode,
                KhasraNo = s.Khasra_No ?? searched,
                SearchedKhasraNo = searched,
                OwnerName = s.OwnerName,
                FatherName = s.FatherName,
                FarmSize = area,
                PatwariHalka = s.PatwariHalka,
                BasraNo = s.Basra_No,
                OwnerType = s.OwnerType,
                BhuiyanLastUpdatedOn = DateTime.TryParse(s.LastUpdatedOn, CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, out var d) ? d : null,
                SinchitAsinchit = SinchitAsinchit(s),
                SichaiId = SichaiId(s),
                BookletNo = s.loanbook ?? "",
                IsJoint = s.jodtDetails == "सयुक्त",
            });
        }
        return Result<VerifiedLand>.Success(new VerifiedLand(rows, raw));
    }

    private static decimal Num(string? s) =>
        decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    // same as Node createLandDetailHortiEntryParams (incl. its quirk: ASinchitArea > 0 gives 1)
    private static int SinchitAsinchit(SoilDetailsDto s)
    {
        if (Num(s.SinchitArea) > 0) return 1;
        if (Num(s.ASinchitArea) > 0) return 2;                                   // public form: 2
        if (s.SinchitArea == "0.0000" && s.ASinchitArea == "0.0000") return 2;
        return 0;
    }

    private static int SichaiId(SoilDetailsDto s)
    {
        if (Num(s.IrrigationSorce_GovtWell) > 0 || Num(s.IrrigationSorce_PvtWell) > 0) return 5;
        if (Num(s.IrrigationSorce_GovtCanal) > 0 || Num(s.IrrigationSorce_PvtCanal) > 0) return 3;
        if (Num(s.IrrigationSorce_GovtPond) > 0 || Num(s.IrrigationSorce_PvtPond) > 0) return 4;
        if (Num(s.IrrigationSorce_GovtOther) > 0 || Num(s.IrrigationSorce_PvtOther) > 0) return 9;
        if (Num(s.IrrigationSorce_GovtTubWell) > 0 || Num(s.IrrigationSorce_PvtTubWell) > 0) return 1;
        return 0;
    }
}