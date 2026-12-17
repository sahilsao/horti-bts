
using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.BacklogRegistration;

namespace HortiBts.Api.Repositories.Registration.BacklogRegistration;

public interface IBacklogRegistrationRepository
{
    Task<Result<bool>> SaveLandRecordsAsync(SaveLandRecordsRequest r, string insertedBy, string remoteIp);
    Task<Result<bool>> SaveHortiDetailsAsync(SaveHortiDetailsRequest r, string insertedBy, string remoteIp);
}

public class BacklogRegistrationRepository(IDbConnectionFactory dbFactory, ILogger<BacklogRegistrationRepository> logger) : IBacklogRegistrationRepository
{
    public async Task<Result<bool>> SaveLandRecordsAsync(SaveLandRecordsRequest r, string insertedBy, string remoteIp)
    {
        if (r.Records is null || r.Records.Count == 0)
            return Result<bool>.Failure("No land records found.");

        if (r.VillageCode <= 0 || r.FinancialYear <= 0)
            return Result<bool>.Failure("Invalid village or financial year.");

        // Normalize Khasra numbers once.
        var records = r.Records
            .Select(rec => new
            {
                Record = rec,
                Khasra = (rec.KhasraNo ?? "")
                    .Replace('-', '/')
                    .Trim()
            })
            .ToList();

        if (records.Any(x => string.IsNullOrWhiteSpace(x.Khasra)))
            return Result<bool>.Failure("Invalid Khasra number found.");

        using var connection = dbFactory.CreateConnection(HortiDb.Bts);
        await connection.OpenAsync();

        using var tx = await connection.BeginTransactionAsync();

        const string apiSql = """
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

        static string? Cut(string? v, int max) => v is not null && v.Length > max ? v[..max] : v;

        foreach (var s in r.ApiRecords)
        {
            await connection.ExecuteAsync(apiSql, new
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

        try
        {
            // Match Angular allkhasraLandDetails:
            // Exclude records belonging to the same farmer.
            const string checkSql = """
                SELECT COUNT(*)
                FROM land_details_horti
                WHERE village_code = @VillageCode
                  AND khasra_no = @Khasra
                  AND hf_id <> @HfId
                  AND financial_year = @Year
                """;

            foreach (var item in records)
            {
                var taken = await connection.ExecuteScalarAsync<int>(
                    checkSql,
                    new
                    {
                        r.VillageCode,
                        item.Khasra,
                        r.HfId,
                        Year = r.FinancialYear
                    },
                    tx);

                if (taken > 0)
                {
                    await tx.RollbackAsync();

                    return Result<bool>.Failure(
                        $"Khasra {item.Khasra} is already registered by another farmer.");
                }
            }

            // Match Angular getMultiRowInsertIgnoreClauseWithParams.
            const string insertSql = """
                INSERT IGNORE INTO land_details_horti
                (
                    fd_id,
                    hf_id,
                    uf_id,
                    village_code,
                    rheo_id,
                    OwnerName,
                    FatherName,
                    booklet_no,
                    sinchit_asinchit,
                    sichai_id,
                    patwari_halka,
                    khasra_no,
                    basra_no,
                    area,
                    is_girdawari,
                    ownertype,
                    bhuiyanlastupdatedon,
                    society_id,
                    operation,
                    type,
                    is_verified,
                    ip_address,
                    flag,
                    noadhaardata,
                    financial_year,
                    created_by
                )
                VALUES
                (
                    @FdId,
                    @HfId,
                    @UfId,
                    @VillageCode,
                    @UserId,
                    @OwnerName,
                    @FatherName,
                    '',
                    1,
                    0,
                    @PatwariHalka,
                    @Khasra,
                    @Basra,
                    @Area,
                    'N',
                    @OwnerType,
                    @BhuiyanDate,
                    @UserId,
                    'INSERT',
                    'RG',
                    1,
                    @Ip,
                    'N',
                    'N',
                    @Year,
                    @UserId
                )
                """;
            var inserted = 0;
            foreach (var item in records)
            {
                var rec = item.Record;

                logger.LogInformation(
                    "Saving land record: VillageCode={VillageCode}, Khasra={Khasra}, FY={Year}, HFID={HfId}",
                    r.VillageCode,
                    item.Khasra,
                    r.FinancialYear,
                    r.HfId);

                var affectedRows = await connection.ExecuteAsync(
                    insertSql,
                    new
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
                        Basra = r.SearchedKhasraNo.Replace('-', '/'),
                        Area = rec.FarmSize,
                        OwnerType = rec.OwnerType,
                        BhuiyanDate = rec.BhuiyanLastUpdatedOn,
                        Ip = remoteIp,
                        Year = r.FinancialYear
                    },
                    tx);

                inserted += affectedRows;

                if (affectedRows == 0)
                {
                    logger.LogWarning(
                        "Land record skipped by INSERT IGNORE: Village={VillageCode}, Khasra={Khasra}, FY={Year}, HFID={HfId}",
                        r.VillageCode,
                        item.Khasra,
                        r.FinancialYear,
                        r.HfId);
                }
            }


            if (inserted == 0)
            {
                await tx.RollbackAsync();
                return Result<bool>.Failure("These khasras are already saved.");
            }

            await tx.CommitAsync();

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();

            logger.LogError(
                ex,
                "Saving land records failed for HFID={HfId}, VillageCode={VillageCode}, FY={Year}",
                r.HfId,
                r.VillageCode,
                r.FinancialYear);

            return Result<bool>.Failure(
                "Failed to save land records.");
        }
    }

    public async Task<Result<bool>> SaveHortiDetailsAsync(SaveHortiDetailsRequest r, string insertedBy, string remoteIp)
    {
        using var connection = dbFactory.CreateConnection(HortiDb.Bts);
        await connection.OpenAsync();
        using var tx = await connection.BeginTransactionAsync();
        try
        {
            // Server-side area check: crop area per khasra must not exceed the land area
            foreach (var g in r.Crops.GroupBy(c => (c.VillageCode, c.KhasraNo)))
            {
                var checkAreaSql = """
                SELECT SUM(area) FROM land_details_horti
                WHERE hf_id = @HfId AND village_code = @V AND khasra_no = @K
                """;
                var land = await connection.ExecuteScalarAsync<decimal?>(checkAreaSql, new { r.HfId, V = g.Key.VillageCode, K = g.Key.KhasraNo }, tx);

                if (land is null || g.Sum(c => c.Area) > land)
                {
                    await tx.RollbackAsync();
                    return Result<bool>.Failure($"Crop area exceeds land area for khasra {g.Key.KhasraNo}.");
                }

            }

            // 1. Machinery (optional)
            foreach (var m in r.Machinery)
            {
                var insertedMachinery = """
                INSERT INTO equipment_details_self_owned
                    (fs_id, uf_id, hf_id, fd_id, village_code, machinary_id, quantity,
                     data_source, created_by, ip_address, rheo_id, financial_year)
                VALUES
                    (@FsId, @UfId, @HfId, @FdId, @Village, @MachineryId, @Quantity,
                     'HORTI', @UserId, @Ip, @UserId, @Year)
                """;

                await connection.ExecuteAsync(insertedMachinery, new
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

            // 2. Schemes: main row, then benefit rows and khasra rows
            foreach (var s in r.Schemes)
            {
                var insertedScheme = """
                INSERT INTO equipment_details_govt_schemes
                    (scheme_type, schcme_id, component_id, benefit_type, unit, benefit, quantity, area, cash,
                     khasra_no, fs_id, uf_id, hf_id, fd_id, created_by, ip_address, data_source,
                     rheo_id, village_code, financial_year)
                VALUES
                    (@SchemeType, @SchemeId, @ComponentId, @BenefitType, @Unit, @BenefitCsv, @Quantity, @Area, @Cash,
                     @KhasraCsv, @FsId, @UfId, @HfId, @FdId, @UserId, @Ip, 'HORTI',
                     @UserId, @Village, @Year)
                """;
                await connection.ExecuteAsync(insertedScheme, new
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
                    var insertedBenefit = """
                    INSERT INTO govt_schemes_benefit_details
                        (schcme_id, component_id, benefit_type, benefit, uf_id, hf_id, fd_id,
                         created_by, ip_address, data_source, rheo_id, village_code, financial_year)
                    VALUES
                        (@SchemeId, @ComponentId, @BenefitType, @Benefit, @UfId, @HfId, @FdId,
                         @UserId, @Ip, 'HORTI', @UserId, @Village, @Year)
                    """;
                    await connection.ExecuteAsync(insertedBenefit, new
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


                    foreach (var k in s.Khasras)
                    {
                        var insertedKhasra = """
                        INSERT INTO govt_schemes_khasra_details
                            (schcme_id, component_id, khasra_no, uf_id, hf_id, fd_id,
                            created_by, ip_address, data_source, rheo_id, village_code, financial_year)
                        VALUES
                            (@SchemeId, @ComponentId, @Khasra, @UfId, @HfId, @FdId,
                            @UserId, @Ip, 'HORTI', @UserId, @Village, @Year)
                        """;
                        await connection.ExecuteAsync(insertedKhasra, new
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

                // 3. Crops: merge rows with the same village, khasra and crop (Angular did this), then insert
                var crops = r.Crops
                    .GroupBy(c => (c.VillageCode, c.KhasraNo, c.CropCode))
                    .Select(g => g.First() with { Area = g.Sum(x => x.Area) });

                foreach (var c in crops)
                {
                    var insertedCrop = """
                    INSERT INTO crop_details_horti
                        (fs_id, uf_id, hf_id, fd_id, year, crop_season, crop_code, crop_category, ccrop_area,
                        village_code, khasra_no, ip_address, ccrop_veriety, data_source,
                        is_join, is_seed, created_by, rheo_id, financial_year)
                    VALUES
                        (@FsId, @UfId, @HfId, @FdId, @Year, @Season, @CropCode, @CropCategory, @Area,
                        @Village, @Khasra, @Ip, @Variety, 'HORTI',
                        @IsJoin, @IsSeed, @UserId, @UserId, @Year)
                    """;
                    await connection.ExecuteAsync(insertedCrop, new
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
            }

            await tx.CommitAsync();
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            logger.LogError(ex, "Saving horti details failed for HFID={HfId}", r.HfId);
            return Result<bool>.Failure("Failed to save details.");
        }
    }
}
