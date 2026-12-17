
using HortiBts.Api.Repositories.InvalidWords;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.InvalidWords;
using HortiBts.Shared.Dtos.Soil;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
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
    Task<Result<List<SoilDetailsDto>>> GetSoilDetailsAsync(
        string villageCode, string khasraNo, CancellationToken ct);

    // New crop-detail functionality
    Task<Result<List<SoilDetailsDto>>> GetCropDetailsAsync(
        string villageCode, string khasraNo, CancellationToken ct);

    // New bulk crop-detail functionality
    Task<Result<List<SoilDetailsDto>>> GetMultipleCropDetailsAsync(
        List<GirdawariSearchParam> parameters, CancellationToken ct);
}

public sealed class SoilDetailsService(
    HttpClient http,
    IOptions<SoilServiceOptions> options,
    IInvalidWordsRepository invalidWordsRepository,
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
    public Task<Result<List<SoilDetailsDto>>> GetSoilDetailsAsync(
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
    public Task<Result<List<SoilDetailsDto>>> GetCropDetailsAsync(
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
    public async Task<Result<List<SoilDetailsDto>>> GetMultipleCropDetailsAsync(
        List<GirdawariSearchParam> parameters,
        CancellationToken ct)
    {
        var finalResult = new List<SoilDetailsDto>();

        foreach (var item in parameters)
        {
            ct.ThrowIfCancellationRequested();

            var result = await GetCropDetailsAsync(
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

            var records = JsonSerializer.Deserialize<List<SoilDetailsDto>>(json, JsonOptions) ?? [];

            if (records.Count > 0 && records[0].Status == "0")
                records = [];

            // Validate owner names only for the soil-details operation.
            if (operation == SoilOperation && records.Count > 0)
            {
                var wordsResult = await invalidWordsRepository.GetInvalidWordsAsync();

                if (!wordsResult.IsSuccess || wordsResult.Data is null)
                {
                    logger.LogError(
                        "Unable to retrieve invalid words for owner-name validation: {Error}",
                        wordsResult.Error);

                    return Result<List<SoilDetailsDto>>.Failure(
                        "Unable to validate owner names.");
                }

                foreach (var record in records)
                {
                    var validation = await ValidateOwnerAsync(
                        record, wordsResult.Data);

                    if (!validation.IsSuccess)
                    {
                        return Result<List<SoilDetailsDto>>.Failure(
                            validation.Error ?? "Owner-name validation failed.");
                    }

                    record.isValid = validation.Data;
                }
            }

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

    private async Task<Result<bool>> ValidateOwnerAsync(
    SoilDetailsDto record,
    List<InvalidWordsDto> invalidWords)
    {
        var allowedOwnerTypes = new[] { 0, 1, 3, 4, 6 };

        if (!int.TryParse(record.OwnerTypeCode, out var ownerType) ||
            !allowedOwnerTypes.Contains(ownerType) ||
            record.jodtId == "3")
        {
            return Result<bool>.Success(false);
        }

        if (ownerType == 0)
        {
            return Result<bool>.Success(record.MutationReasonId == "26");
        }

        var ownerName = record.OwnerName ?? string.Empty;

        try
        {
            var validPatterns = invalidWords
                .Where(x => !string.IsNullOrWhiteSpace(x.ValidWords))
                .SelectMany(x => x.ValidWords!.Split(','))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            var invalidPatterns = invalidWords
                .Where(x => !string.IsNullOrWhiteSpace(x.InvalidWords))
                .SelectMany(x => x.InvalidWords!.Split(','))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            // Valid words take precedence over invalid words.
            if (validPatterns.Any(pattern =>
                    Regex.IsMatch(ownerName, pattern, RegexOptions.None,
                        TimeSpan.FromSeconds(2))))
            {
                return Result<bool>.Success(true);
            }

            var isInvalid = invalidPatterns.Any(pattern =>
                Regex.IsMatch(ownerName, pattern, RegexOptions.None,
                    TimeSpan.FromSeconds(2)));

            return Result<bool>.Success(!isInvalid);
        }
        catch (RegexMatchTimeoutException ex)
        {
            logger.LogError(ex, "Owner-name validation regex timed out.");
            return Result<bool>.Failure("Owner-name validation timed out.");
        }
        catch (ArgumentException ex)
        {
            logger.LogError(ex, "Invalid regex pattern in mas_invalid_words.");
            return Result<bool>.Failure("Invalid owner-name validation pattern.");
        }
    }
}
