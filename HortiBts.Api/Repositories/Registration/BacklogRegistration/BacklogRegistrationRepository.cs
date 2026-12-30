using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.BacklogRegistration;

namespace HortiBts.Api.Repositories.Registration.BacklogRegistration;

public class BacklogRegistrationRepository(MySqlConnectionFactory dbFactory, ILogger<BacklogRegistrationRepository> logger)
{
    // ───────────────────────── SQL ─────────────────────────

    private const string ApiInsertSql = """
        INSERT INTO land_api_horti
            (uf_id, hf_id, Sampledate, OwnerName, farmerNameLocal, FatherName, FatherNameLocal,
            Gender, AadhaarNo, MobileNo, Address, AddressLocal, Khasra_No, Basra_No, DagNO,
            LongitudeNew, LontitudeNew, FarmSize, Irrigation_RainFed, StateCode, Distname, Distcode,
            Tehsilname, Tehsilcode, BlockName, BlockCode, VillageName, VillageNo, Status,
            VillageCensus, PatwariHalka, SinchitArea, ASinchitArea,
            IrrigationSorce_GovtWell, IrrigationSorce_PvtWell, IrrigationSorce_GovtCanal, IrrigationSorce_PvtCanal,
            IrrigationSorce_GovtPond, IrrigationSorce_PvtPond, IrrigationSorce_GovtPumpDiesel, IrrigationSorce_PvtPumpDiesel,
            IrrigationSorce_GovtPumpElectric, IrrigationSorce_PvtPumpElectric, IrrigationSorce_GovtOther, IrrigationSorce_PvtOther,
            IrrigationSorce_GovtTubWell, IrrigationSorce_PvtTubWell,
            loanbook, familydetails, jodtId, jodtDetails, OwnerType, OwnerTypeCode, LastUpdatedOn,
            created_by, ip_address, is_rheo_verified)
        VALUES
            (@UfId, @HfId, @Sampledate, @OwnerName, @farmerNameLocal, @FatherName, @FatherNameLocal,
            @Gender, @AadhaarNo, @MobileNo, @Address, @AddressLocal, @Khasra_No, @Basra_No, @DagNO,
            @LongitudeNew, @LontitudeNew, @FarmSize, @Irrigation_RainFed, @StateCode, @Distname, @Distcode,
            @Tehsilname, @Tehsilcode, @BlockName, @BlockCode, @VillageName, @VillageNo, @Status,
            @VillageCensus, @PatwariHalka, @SinchitArea, @ASinchitArea,
            @IrrigationSorce_GovtWell, @IrrigationSorce_PvtWell, @IrrigationSorce_GovtCanal, @IrrigationSorce_PvtCanal,
            @IrrigationSorce_GovtPond, @IrrigationSorce_PvtPond, @IrrigationSorce_GovtPumpDiesel, @IrrigationSorce_PvtPumpDiesel,
            @IrrigationSorce_GovtPumpElectric, @IrrigationSorce_PvtPumpElectric, @IrrigationSorce_GovtOther, @IrrigationSorce_PvtOther,
            @IrrigationSorce_GovtTubWell, @IrrigationSorce_PvtTubWell,
            @loanbook, @familydetails, @jodtId, @jodtDetails, @OwnerType, @OwnerTypeCode, @LastUpdatedOn,
            @UserId, @Ip, 1)
        """;

    // Match Angular allkhasraLandDetails: exclude records belonging to the same farmer.
    private const string LandCheckSql = """
        SELECT COUNT(*)
        FROM land_details_horti
        WHERE village_code = @VillageCode
          AND khasra_no = @Khasra
          AND hf_id <> @HfId
          AND financial_year = @Year
        """;

    // Match Angular getMultiRowInsertIgnoreClauseWithParams.
    private const string LandInsertSql = """
        INSERT IGNORE INTO land_details_horti
        (
            fd_id, hf_id, uf_id, village_code, rheo_id, OwnerName, FatherName, booklet_no,
            sinchit_asinchit, sichai_id, patwari_halka, khasra_no, basra_no, area, is_girdawari,
            ownertype, bhuiyanlastupdatedon, society_id, operation, type, is_verified,
            ip_address, flag, noadhaardata, financial_year, created_by
        )
        VALUES
        (
            @FdId, @HfId, @UfId, @VillageCode, @UserId, @OwnerName, @FatherName, '',
            1, 0, @PatwariHalka, @Khasra, @Basra, @Area, 'N',
            @OwnerType, @BhuiyanDate, @UserId, 'INSERT', 'RG', 1,
            @Ip, 'N', 'N', @Year, @UserId
        )
        """;

    private const string CropAreaCheckSql = """
        SELECT SUM(area) FROM land_details_horti
        WHERE hf_id = @HfId AND village_code = @V AND khasra_no = @K AND financial_year = @Year
        """;

    private const string MachinerySql = """
        INSERT INTO equipment_details_self_owned
            (fs_id, uf_id, hf_id, fd_id, village_code, machinary_id, quantity,
             data_source, created_by, ip_address, rheo_id, financial_year)
        VALUES
            (@FsId, @UfId, @HfId, @FdId, @Village, @MachineryId, @Quantity,
             'HORTI', @UserId, @Ip, @UserId, @Year)
        """;

    private const string SchemeSql = """
        INSERT INTO equipment_details_govt_schemes
            (scheme_type, schcme_id, component_id, benefit_type, unit, benefit, quantity, area, cash,
             khasra_no, fs_id, uf_id, hf_id, fd_id, created_by, ip_address, data_source,
             rheo_id, village_code, financial_year)
        VALUES
            (@SchemeType, @SchemeId, @ComponentId, @BenefitType, @Unit, @BenefitCsv, @Quantity, @Area, @Cash,
             @KhasraCsv, @FsId, @UfId, @HfId, @FdId, @UserId, @Ip, 'HORTI',
             @UserId, @Village, @Year)
        """;

    private const string BenefitSql = """
        INSERT INTO govt_schemes_benefit_details
            (schcme_id, component_id, benefit_type, benefit, uf_id, hf_id, fd_id,
             created_by, ip_address, data_source, rheo_id, village_code, financial_year)
        VALUES
            (@SchemeId, @ComponentId, @BenefitType, @Benefit, @UfId, @HfId, @FdId,
             @UserId, @Ip, 'HORTI', @UserId, @Village, @Year)
        """;

    private const string KhasraSql = """
        INSERT INTO govt_schemes_khasra_details
            (schcme_id, component_id, khasra_no, uf_id, hf_id, fd_id,
             created_by, ip_address, data_source, rheo_id, village_code, financial_year)
        VALUES
            (@SchemeId, @ComponentId, @Khasra, @UfId, @HfId, @FdId,
             @UserId, @Ip, 'HORTI', @UserId, @Village, @Year)
        """;

    private const string CropSql = """
        INSERT INTO crop_details_horti
            (fs_id, uf_id, hf_id, fd_id, year, crop_season, crop_code, crop_category, ccrop_area,
             village_code, khasra_no, ip_address, ccrop_veriety, data_source,
             is_join, is_seed, created_by, rheo_id, financial_year)
        VALUES
            (@FsId, @UfId, @HfId, @FdId, @Year, @Season, @CropCode, @CropCategory, @Area,
             @Village, @Khasra, @Ip, @Variety, 'HORTI',
             @IsJoin, @IsSeed, @UserId, @UserId, @Year)
        """;

    private static string? Cut(string? v, int max) => v is not null && v.Length > max ? v[..max] : v;

    // ───────────────────────── Land records ─────────────────────────

    public async Task<Result<bool>> SaveLandRecordsAsync(SaveLandRecordsRequest r, string insertedBy, string remoteIp)
    {
        if (r.Records is null || r.Records.Count == 0)
            return Result<bool>.Failure("No land records found.");

        if (r.VillageCode <= 0 || r.FinancialYear <= 0)
            return Result<bool>.Failure("Invalid village or financial year.");

        if (string.IsNullOrWhiteSpace(r.SearchedKhasraNo))
            return Result<bool>.Failure("Searched khasra number is missing.");

        // Normalize Khasra numbers once.
        var records = r.Records
            .Select(rec => new
            {
                Record = rec,
                Khasra = (rec.KhasraNo ?? "").Replace('-', '/').Trim()
            })
            .ToList();

        if (records.Any(x => string.IsNullOrWhiteSpace(x.Khasra)))
            return Result<bool>.Failure("Invalid Khasra number found.");

        var apiRecords = r.ApiRecords ?? [];
        var basra = r.SearchedKhasraNo.Replace('-', '/');

        using var connection = dbFactory.CreateConnection(HortiDb.Bts);
        await connection.OpenAsync();

        // The duplicate check and the insert are two steps, so two officers saving the same
        // village/year at the same moment could both pass the check. A named lock serialises them.
        var lockName = $"bl-land-{r.VillageCode}-{r.FinancialYear}";
        var locked = await connection.ExecuteScalarAsync<int?>("SELECT GET_LOCK(@lockName, 10)", new { lockName });
        if (locked != 1)
            return Result<bool>.Failure("Another entry for this village is being saved. Please try again in a moment.");

        try
        {
            await using var tx = await connection.BeginTransactionAsync();   // disposed without Commit = rolled back

            foreach (var s in apiRecords)
            {
                await connection.ExecuteAsync(ApiInsertSql, new
                {
                    r.UfId,
                    r.HfId,
                    s.Sampledate,
                    s.OwnerName,
                    s.farmerNameLocal,
                    s.FatherName,
                    s.FatherNameLocal,
                    s.Gender,
                    s.AadhaarNo,
                    s.MobileNo,
                    Address = Cut(s.Address, 50),
                    AddressLocal = Cut(s.AddressLocal, 50),
                    s.Khasra_No,
                    s.Basra_No,
                    s.DagNO,
                    s.LongitudeNew,
                    s.LontitudeNew,
                    s.FarmSize,
                    s.Irrigation_RainFed,
                    s.StateCode,
                    s.Distname,
                    s.Distcode,
                    s.Tehsilname,
                    s.Tehsilcode,
                    s.BlockName,
                    s.BlockCode,
                    s.VillageName,
                    s.VillageNo,
                    s.Status,
                    s.VillageCensus,
                    s.PatwariHalka,
                    s.SinchitArea,
                    s.ASinchitArea,
                    s.IrrigationSorce_GovtWell,
                    s.IrrigationSorce_PvtWell,
                    s.IrrigationSorce_GovtCanal,
                    s.IrrigationSorce_PvtCanal,
                    s.IrrigationSorce_GovtPond,
                    s.IrrigationSorce_PvtPond,
                    s.IrrigationSorce_GovtPumpDiesel,
                    s.IrrigationSorce_PvtPumpDiesel,
                    s.IrrigationSorce_GovtPumpElectric,
                    s.IrrigationSorce_PvtPumpElectric,
                    s.IrrigationSorce_GovtOther,
                    s.IrrigationSorce_PvtOther,
                    s.IrrigationSorce_GovtTubWell,
                    s.IrrigationSorce_PvtTubWell,
                    s.loanbook,
                    s.familydetails,
                    s.jodtId,
                    s.jodtDetails,
                    s.OwnerType,
                    s.OwnerTypeCode,
                    s.LastUpdatedOn,
                    UserId = insertedBy,
                    Ip = remoteIp
                }, tx);
            }

            foreach (var item in records)
            {
                var taken = await connection.ExecuteScalarAsync<int>(
                    LandCheckSql,
                    new { r.VillageCode, item.Khasra, r.HfId, Year = r.FinancialYear },
                    tx);

                if (taken > 0)
                    return Result<bool>.Failure($"Khasra {item.Khasra} is already registered by another farmer.");
            }

            var inserted = 0;
            foreach (var item in records)
            {
                var rec = item.Record;

                logger.LogInformation(
                    "Saving land record: VillageCode={VillageCode}, Khasra={Khasra}, FY={Year}, HFID={HfId}",
                    r.VillageCode, item.Khasra, r.FinancialYear, r.HfId);

                var affectedRows = await connection.ExecuteAsync(LandInsertSql, new
                {
                    r.FdId,
                    r.HfId,
                    r.UfId,
                    r.VillageCode,
                    UserId = insertedBy,
                    rec.OwnerName,
                    rec.FatherName,
                    rec.PatwariHalka,
                    Khasra = item.Khasra,
                    Basra = basra,
                    Area = rec.FarmSize,
                    OwnerType = rec.OwnerType,
                    BhuiyanDate = rec.BhuiyanLastUpdatedOn,
                    Ip = remoteIp,
                    Year = r.FinancialYear
                }, tx);

                inserted += affectedRows;

                if (affectedRows == 0)
                {
                    logger.LogWarning(
                        "Land record skipped by INSERT IGNORE: Village={VillageCode}, Khasra={Khasra}, FY={Year}, HFID={HfId}",
                        r.VillageCode, item.Khasra, r.FinancialYear, r.HfId);
                }
            }

            if (inserted == 0)
                return Result<bool>.Failure("These khasras are already saved.");

            await tx.CommitAsync();
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Saving land records failed for HFID={HfId}, VillageCode={VillageCode}, FY={Year}",
                r.HfId, r.VillageCode, r.FinancialYear);

            return Result<bool>.Failure("Failed to save land records.");
        }
        finally
        {
            try { await connection.ExecuteScalarAsync<int?>("SELECT RELEASE_LOCK(@lockName)", new { lockName }); }
            catch { /* the lock is released automatically when the connection closes */ }
        }
    }

    // ───────────────────────── Scheme / crop / machinery ─────────────────────────

    public async Task<Result<bool>> SaveHortiDetailsAsync(SaveHortiDetailsRequest r, string insertedBy, string remoteIp)
    {
        using var connection = dbFactory.CreateConnection(HortiDb.Bts);
        await connection.OpenAsync();
        await using var tx = await connection.BeginTransactionAsync();       // disposed without Commit = rolled back

        try
        {
            // Server-side area check: crop area per khasra (per year) must not exceed the land area
            foreach (var g in r.Crops.GroupBy(c => (c.VillageCode, c.KhasraNo, c.FinYear)))
            {
                var land = await connection.ExecuteScalarAsync<decimal?>(
                    CropAreaCheckSql,
                    new { r.HfId, V = g.Key.VillageCode, K = g.Key.KhasraNo, Year = g.Key.FinYear },
                    tx);

                if (land is null || g.Sum(c => c.Area) > land)
                    return Result<bool>.Failure($"Crop area exceeds land area for khasra {g.Key.KhasraNo}.");
            }

            // 1. Machinery (optional)
            foreach (var m in r.Machinery)
            {
                await connection.ExecuteAsync(MachinerySql, new
                {
                    r.FsId,
                    r.UfId,
                    r.HfId,
                    r.FdId,
                    Village = m.VillageCode,
                    m.MachineryId,
                    m.Quantity,
                    UserId = insertedBy,
                    Ip = remoteIp,
                    Year = m.FinYear
                }, tx);
            }

            // 2. Schemes: one main row, then one row per benefit, then one row per khasra
            foreach (var s in r.Schemes)
            {
                await connection.ExecuteAsync(SchemeSql, new
                {
                    s.SchemeType,
                    s.SchemeId,
                    s.ComponentId,
                    s.BenefitType,
                    s.Unit,
                    BenefitCsv = string.Join(",", s.Benefits),
                    s.Quantity,
                    s.Area,
                    s.Cash,
                    KhasraCsv = string.Join(",", s.Khasras),
                    r.FsId,
                    r.UfId,
                    r.HfId,
                    r.FdId,
                    UserId = insertedBy,
                    Ip = remoteIp,
                    Village = s.VillageCode,
                    Year = s.FinYear
                }, tx);

                foreach (var b in s.Benefits)
                {
                    await connection.ExecuteAsync(BenefitSql, new
                    {
                        s.SchemeId,
                        s.ComponentId,
                        s.BenefitType,
                        Benefit = b,
                        r.UfId,
                        r.HfId,
                        r.FdId,
                        UserId = insertedBy,
                        Ip = remoteIp,
                        Village = s.VillageCode,
                        Year = s.FinYear
                    }, tx);
                }

                // khasra rows belong to the scheme, not to each benefit
                foreach (var k in s.Khasras)
                {
                    await connection.ExecuteAsync(KhasraSql, new
                    {
                        s.SchemeId,
                        s.ComponentId,
                        Khasra = k,
                        r.UfId,
                        r.HfId,
                        r.FdId,
                        UserId = insertedBy,
                        Ip = remoteIp,
                        Village = s.VillageCode,
                        Year = s.FinYear
                    }, tx);
                }
            }

            // 3. Crops: once per request. Merge rows with the same village, khasra and crop (Angular did this).
            var crops = r.Crops
                .GroupBy(c => (c.VillageCode, c.KhasraNo, c.CropCode))
                .Select(g => g.First() with { Area = g.Sum(x => x.Area) });

            foreach (var c in crops)
            {
                await connection.ExecuteAsync(CropSql, new
                {
                    r.FsId,
                    r.UfId,
                    r.HfId,
                    r.FdId,
                    Year = c.FinYear,
                    c.Season,
                    c.CropCode,
                    c.CropCategory,
                    c.Area,
                    Village = c.VillageCode,
                    Khasra = c.KhasraNo,
                    Ip = remoteIp,
                    c.Variety,
                    c.IsJoin,
                    c.IsSeed,
                    UserId = insertedBy
                }, tx);
            }

            await tx.CommitAsync();
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Saving horti details failed for HFID={HfId}", r.HfId);
            return Result<bool>.Failure("Failed to save details.");
        }
    }
}