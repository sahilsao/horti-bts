
using HortiBts.Shared.Common;
using HortiBts.Shared.Models.Soil;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace HortiBts.Api.Services.Soil;

public sealed class SoilServiceOptions
{
    public string Endpoint { get; set; } = "https://bhuiyan.cg.nic.in/GetSoilDetails.asmx";
    public string DeptId { get; set; } = "fooddept";
    public string Key { get; set; } = "food@^652!192";
}

public interface ISoilDetailsService
{
    // Existing functionality
    Task<Result<List<SoilDetailsDto>>> GetAsync(
        string villageCode, string khasraNo, CancellationToken ct);

    // New crop-detail functionality
    Task<Result<List<SoilDetailsDto>>> GetCropAsync(
        string villageCode, string khasraNo, CancellationToken ct);

    // New bulk crop-detail functionality
    Task<Result<List<SoilDetailsDto>>> GetMultipleAsync(
        List<GirdawariSearchParam> parameters, CancellationToken ct);
}

public sealed class SoilDetailsService(
    HttpClient http,
    IOptions<SoilServiceOptions> options,
    ILogger<SoilDetailsService> logger) : ISoilDetailsService
{
    private const string SoilOperation = "GetSoilDetailsWSJSon";
    private const string CropOperation = "GetCropDetailWSJSon";

    private static readonly XNamespace Soap =
        "http://schemas.xmlsoap.org/soap/envelope/";

    private static readonly XNamespace Tns =
        "http://cg.nic.in/bhuiyan/";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    // EXISTING: GetSoilDetailsWSJSon
    public Task<Result<List<SoilDetailsDto>>> GetAsync(
        string villageCode,
        string khasraNo,
        CancellationToken ct)
    {
        return ExecuteAsync(
            SoilOperation,
            villageCode,
            khasraNo,
            ct);
    }

    // NEW: GetCropDetailWSJSon
    public Task<Result<List<SoilDetailsDto>>> GetCropAsync(
        string villageCode,
        string khasraNo,
        CancellationToken ct)
    {
        return ExecuteAsync(
            CropOperation,
            villageCode,
            khasraNo,
            ct);
    }

    // NEW: Multiple Khasra crop details
    public async Task<Result<List<SoilDetailsDto>>> GetMultipleAsync(
        List<GirdawariSearchParam> parameters,
        CancellationToken ct)
    {
        var finalResult = new List<SoilDetailsDto>();

        foreach (var item in parameters)
        {
            ct.ThrowIfCancellationRequested();

            var result = await GetCropAsync(
                item.Village_Code.ToString(),
                item.Khasra_No,
                ct);

            if (!result.IsSuccess)
            {
                logger.LogError(
                    "Crop lookup failed for Village {Village}, Khasra {Khasra}",
                    item.Village_Code,
                    item.Khasra_No);

                return Result<List<SoilDetailsDto>>.Failure(
                    $"Crop lookup failed for Village {item.Village_Code}, Khasra {item.Khasra_No}.");
            }

            if (result.Data is { Count: > 0 })
                finalResult.AddRange(result.Data);
        }

        return Result<List<SoilDetailsDto>>.Success(finalResult);
    }

    // Common SOAP execution for both operations
    private async Task<Result<List<SoilDetailsDto>>> ExecuteAsync(
        string operation,
        string villageCode,
        string khasraNo,
        CancellationToken ct)
    {
        try
        {
            var o = options.Value;

            var envelope = new XDocument(
                new XDeclaration("1.0", "utf-8", null),
                new XElement(Soap + "Envelope",
                    new XAttribute(
                        XNamespace.Xmlns + "soap",
                        Soap.NamespaceName),
                    new XElement(Soap + "Body",
                        new XElement(Tns + operation,
                            new XElement(Tns + "VillageCensuscode", villageCode),
                            new XElement(Tns + "KhasraNo", khasraNo),
                            new XElement(Tns + "deptid", o.DeptId),
                            new XElement(Tns + "key", o.Key)))));

            using var content = new StringContent(
                envelope.ToString(SaveOptions.DisableFormatting),
                Encoding.UTF8,
                "text/xml");

            content.Headers.Add(
                "SOAPAction",
                $"\"{Tns.NamespaceName}{operation}\"");

            using var response = await http.PostAsync(
                o.Endpoint,
                content,
                ct);

            var body = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogError(
                    "{Operation} returned {Status}: {Body}",
                    operation,
                    (int)response.StatusCode,
                    body);

                return Result<List<SoilDetailsDto>>.Failure(
                    $"Land record service returned {(int)response.StatusCode}.");
            }

            var json = XDocument.Parse(body)
                .Descendants()
                .FirstOrDefault(e =>
                    e.Name.LocalName == $"{operation}Result")?.Value;

            if (string.IsNullOrWhiteSpace(json))
            {
                return Result<List<SoilDetailsDto>>.Failure(
                    $"{operation} returned an empty result.");
            }

            var records =
                JsonSerializer.Deserialize<List<SoilDetailsDto>>(
                    json,
                    JsonOptions) ?? [];

            // Existing no-record handling
            if (records.Count > 0 && records[0].Status == "0")
                records = [];

            return Result<List<SoilDetailsDto>>.Success(records);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "{Operation} failed for village {Village}, khasra {Khasra}",
                operation,
                villageCode,
                khasraNo);

            return Result<List<SoilDetailsDto>>.Failure(
                $"{operation} lookup failed: {ex.Message}");
        }
    }
}
