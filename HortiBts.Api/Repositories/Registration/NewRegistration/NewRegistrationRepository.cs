
using System.Data;
using Dapper;
using HortiBts.Api.Data;
using HortiBts.Api.Services.Land;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.NewRegistration;
using MySqlConnector;

namespace HortiBts.Api.Repositories.Registration.NewRegistration;

public interface INewRegistrationRepository
{
    Task<Result<List<BeneficiaryHistoryCheckDto>>> GetBeneficiaryHistoryCheckAsync(int ufId, string khasraNo, string componentId, string villageCode);

    Task<Result<SubmitApplicationResult>> SubmitApplicationAsync(SubmitApplicationRequest r, string clientIp, CancellationToken ct);

    Task<Result<ApplicationDetailDto>> GetApplicationDetailAsync(long applicationId);
    Task<bool> ApplicationMatchesLast4Async(long applicationId, string last4);
}

public class NewRegistrationRepository(IDbConnectionFactory dbFactory, ILogger<NewRegistrationRepository> logger, ILandVerificationService landVerification, ICaptchaService captcha) : INewRegistrationRepository
{
    public async Task<Result<List<BeneficiaryHistoryCheckDto>>> GetBeneficiaryHistoryCheckAsync(
    int ufId, string khasraNo, string componentId, string villageCode)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
            SELECT e.equipment_id AS EquipmentId, e.hf_id AS HfId, e.fd_id AS FdId, e.uf_id AS UfId,
                   e.village_code AS VillageCode, s.scheme_name AS SchemeName, mc.cname AS Cname,
                   mbt.benefit_name_hi AS BenefitNameHi,
                   e.khasra_no AS AttachedKhasra, gs.khasra_no AS SearchKhasra,
                   fy.financial_year AS FinancialYear
            FROM equipment_details_govt_schemes e
            JOIN govt_schemes_khasra_details gs ON gs.fd_id = e.fd_id
            JOIN mas_scheme_horti s ON s.s_id = e.schcme_id AND s.st_id = e.scheme_type
            JOIN mas_component_horti mc ON mc.c_id = e.component_id
            JOIN mas_benefit_type mbt ON mbt.benefit_type_id = e.benefit_type
            JOIN mas_financialyear fy ON fy.id = e.financial_year
            WHERE e.uf_id = @UfId
              AND e.component_id = @ComponentId
              AND gs.khasra_no = @KhasraNo
              AND e.village_code = @VillageCode
              AND e.created_at > DATE_SUB(CURDATE(), INTERVAL 3 YEAR)
            """;
            var rows = await connection.QueryAsync<BeneficiaryHistoryCheckDto>(sql, new
            {
                UfId = ufId,
                ComponentId = componentId,
                KhasraNo = khasraNo.Replace('-', '/'),
                VillageCode = villageCode
            });
            return Result<List<BeneficiaryHistoryCheckDto>>.Success(rows.ToList());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Beneficiary history check failed for khasra {KhasraNo}", khasraNo);
            return Result<List<BeneficiaryHistoryCheckDto>>.Failure("Failed to fetch beneficiary history.");
        }
    }

    private sealed record TakenKhasra(string? Fname, long UfId);

    public async Task<Result<SubmitApplicationResult>> SubmitApplicationAsync(
        SubmitApplicationRequest r, string clientIp, CancellationToken ct)
    {
        // ---------- checks that need no database ----------
        // your captcha verification here, same as the login endpoint, e.g.:
        if (!captcha.Verify(r.CaptchaId, r.CaptchaText)) return Fail("Incorrect captcha.");
        if (!r.AadhaarConsent) return Fail("Aadhaar consent is required.");
        if (r.AadhaarNo.Length != 12 || !r.AadhaarNo.All(char.IsDigit) || !Verhoeff.IsValid(r.AadhaarNo)) return Fail("Invalid Aadhaar number.");
        if (r.AccountNo.Length is < 9 or > 17 || !r.AccountNo.All(char.IsDigit)) return Fail("Invalid account number.");
        if (r.Dob is null) return Fail("Date of birth is required.");
        if (r.Relation is not ("F" or "M" or "H")) return Fail("Relation is required.");
        if (r.Lands.Count == 0) return Fail("At least one verified khasra is required.");
        if (r.Scheme.KhasraNos.Count == 0 || r.Scheme.Area <= 0 || r.Scheme.ComponentId == 0) return Fail("Scheme details are incomplete.");

        // land comes from Bhuiyan, never from the client
        var landRes = await landVerification.GetVerifiedLandAsync(r.Lands, ct);
        if (!landRes.IsSuccess) return Fail(landRes.Error ?? "Land verification failed.");
        var land = landRes.Data!;
        if (land.Rows.Count == 0) return Fail("Land verification failed.");

        var landByKhasra = land.Rows.GroupBy(x => (x.VillageCode, x.KhasraNo))
                                    .ToDictionary(g => g.Key, g => g.Sum(x => x.FarmSize));
        var schemeKhasras = r.Scheme.KhasraNos.Select(k => k.Replace('-', '/')).Distinct().ToList();
        var schemeLand = schemeKhasras.Sum(k => landByKhasra.GetValueOrDefault((r.Scheme.VillageCode, k)));
        if (schemeLand == 0 || r.Scheme.Area > schemeLand) return Fail("Scheme area exceeds the land area.");

        foreach (var g in r.Crops.GroupBy(c => (c.VillageCode, Khasra: c.KhasraNo.Replace('-', '/'))))
        {
            var l = landByKhasra.GetValueOrDefault((g.Key.VillageCode, g.Key.Khasra));
            if (l == 0 || g.Sum(c => c.Area) > l)
                return Fail($"Crop area exceeds the land area for khasra {g.Key.Khasra}.");
        }

        using var con = dbFactory.CreateConnection(HortiDb.Bts);
        if (con.State != ConnectionState.Open) con.Open();

        // entry window, DB clock
        var open = await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM enddate WHERE TYPE='HR' AND enddatetime >= NOW()");
        if (open == 0) return Fail("The registration period has ended.");

        // one submit at a time per farmer
        var lockName = $"app-{r.AadhaarNo}";
        var got = await con.ExecuteScalarAsync<int>("SELECT GET_LOCK(@n, 10)", new { n = lockName });
        if (got != 1) return Fail("Another submission is in progress, please wait and try again.");

        try
        {
            // beneficiary history (last 3 years), by uf_id
            if (r.UfId is > 0)
                foreach (var k in schemeKhasras)
                {
                    var h = await GetBeneficiaryHistoryCheckAsync(r.UfId.Value, k,
                                r.Scheme.ComponentId.ToString(), r.Scheme.VillageCode.ToString());
                    if (h.IsSuccess && h.Data is { Count: > 0 })
                        return Fail($"Khasra {k} already took benefit under '{h.Data[0].SchemeName}' in {h.Data[0].FinancialYear}.");
                }

            // khasra already claimed by another application this year?
            foreach (var l in land.Rows.Select(x => (x.VillageCode, x.KhasraNo)).Distinct())
            {
                var taken = await con.QueryFirstOrDefaultAsync<TakenKhasra>("""
                SELECT ms.farmer_name_hi AS Fname, ld.uf_id AS UfId
                FROM temp_land_details ld
                JOIN temp_mas_farmer ms ON ms.uf_id = ld.uf_id
                WHERE ld.village_code = @Village AND ld.khasra_no = @Khasra AND ld.financial_year = @Fy
                LIMIT 1
                """, new { Village = l.VillageCode, Khasra = l.KhasraNo, Fy = r.FinancialYearId });
                if (taken is not null)
                    return Fail($"Khasra {l.KhasraNo} is already saved for {taken.Fname} (UF ID {taken.UfId}).");
            }

            using var tx = con.BeginTransaction();
            try
            {
                var fy = r.FinancialYearId;
                var dob = r.Dob.Value.ToString("yyyy-MM-dd");
                var last4 = r.AadhaarNo[8..];

                // 1. mas_farmer
                long ufId = r.UfId ?? await con.ExecuteScalarAsync<long?>(
                    "SELECT uf_id FROM mas_farmer WHERE aadhar_number=@a LIMIT 1", new { a = r.AadhaarNo }, tx) ?? 0;
                if (ufId == 0)
                {
                    await con.ExecuteAsync("""
                    INSERT INTO mas_farmer (po_farmercode, aadhar_consent, aadhar_number, aadhar_ref, aadhar_lastfourdigit, aadhar_verified,
                        farmer_name_eng, farmer_name_hi, relation, father_name, dob, category, subcategory, gender, mobile_no,
                        operation, user_id, user_type, ip_address, data_source, financial_year)
                    VALUES (NULL, 1, @Aadhaar, @Last4, @Last4, 'N', @NameEng, @NameHi, @Relation, @Father, @Dob, @Cat, @SubCat, @Gender, @Mobile,
                        'INSERT', NULL, NULL, @Ip, @Src, @Fy)
                    """, new
                    {
                        Aadhaar = r.AadhaarNo,
                        Last4 = last4,
                        NameEng = r.FarmerNameEng,
                        NameHi = r.FarmerNameHi,
                        r.Relation,
                        Father = r.FatherName,
                        Dob = dob,
                        Cat = r.CategoryId,
                        SubCat = r.SubCategoryId,
                        r.Gender,
                        Mobile = r.PrimaryMobile,
                        Ip = clientIp,
                        Src = r.DataSource,
                        Fy = fy
                    }, tx);
                    ufId = await con.ExecuteScalarAsync<long>("SELECT LAST_INSERT_ID()", transaction: tx);
                }

                // 2. mas_farmer_horti
                long hfId = await con.ExecuteScalarAsync<long?>(
                    "SELECT hf_id FROM mas_farmer_horti WHERE uf_id=@ufId LIMIT 1", new { ufId }, tx) ?? 0;
                if (hfId == 0)
                {
                    await con.ExecuteAsync("""
                    INSERT INTO mas_farmer_horti (uf_id, unique_id, po_farmercode, aadhar_consent, aadhar_number, aadhar_lastfourdigit, aadhar_ref,
                        aadhar_verified, farmer_name_eng, farmer_name_hi, relation, father_name, dob, category, subcategory, gender,
                        mobile_no, mobile_no1, operation, user_id, user_type, ip_address, data_source, financial_year)
                    VALUES (@ufId, NULL, NULL, 1, @Aadhaar, @Last4, @Last4, 'N', @NameEng, @NameHi, @Relation, @Father, @Dob, @Cat, @SubCat,
                        @Gender, @Mobile, @Mobile2, 'INSERT', NULL, NULL, @Ip, @Src, @Fy)
                    """, new
                    {
                        ufId,
                        Aadhaar = r.AadhaarNo,
                        Last4 = last4,
                        NameEng = r.FarmerNameEng,
                        NameHi = r.FarmerNameHi,
                        r.Relation,
                        Father = r.FatherName,
                        Dob = dob,
                        Cat = r.CategoryId,
                        SubCat = r.SubCategoryId,
                        r.Gender,
                        Mobile = r.PrimaryMobile,
                        Mobile2 = r.SecondaryMobile,
                        Ip = clientIp,
                        Src = r.DataSource,
                        Fy = fy
                    }, tx);
                    hfId = await con.ExecuteScalarAsync<long>("SELECT LAST_INSERT_ID()", transaction: tx);
                }

                // 3. farmer_detail_horti (one per farmer per year)
                long fdId = await con.ExecuteScalarAsync<long?>(
                    "SELECT fd_id FROM farmer_detail_horti WHERE hf_id=@hfId AND financial_year=@fy LIMIT 1", new { hfId, fy }, tx) ?? 0;
                if (fdId == 0)
                {
                    await con.ExecuteAsync("""
                    INSERT INTO farmer_detail_horti (hf_id, uf_id, fs_id, membership_no, district_census, village_code, address, house_no,
                        ward_no, pincode, data_source, rheo_id, created_by, ip_address, financial_year)
                    VALUES (@hfId, @ufId, @FsId, @Membership, @District, @Village, @Address, @House, @Ward, @Pin, @Src, NULL, NULL, @Ip, @Fy)
                    """, new
                    {
                        hfId,
                        ufId,
                        r.FsId,
                        Membership = r.MembershipNo,
                        District = r.DistrictCode,
                        Village = r.VillageCode,
                        r.Address,
                        House = r.HouseNo,
                        Ward = r.WardNo,
                        Pin = r.PinCode,
                        Src = r.DataSource,
                        Ip = clientIp,
                        Fy = fy
                    }, tx);
                    fdId = await con.ExecuteScalarAsync<long>("SELECT LAST_INSERT_ID()", transaction: tx);
                }

                // 4. bank_detail_horti (dup by hf_id + account_no)
                long bdId = await con.ExecuteScalarAsync<long?>(
                    "SELECT bd_id FROM bank_detail_horti WHERE hf_id=@hfId AND account_no=@acc LIMIT 1", new { hfId, acc = r.AccountNo }, tx) ?? 0;
                if (bdId == 0)
                {
                    await con.ExecuteAsync("""
                    INSERT INTO bank_detail_horti (hf_id, uf_id, fd_id, bank_state, bank_district, bank_code, branch_code, ifsc_code,
                        account_no, data_source, rheo_id, created_by, ipaddress, financial_year)
                    VALUES (@hfId, @ufId, @fdId, @BankState, @BankDistrict, @BankCode, @BranchCode, @Ifsc, @acc, @Src, NULL, NULL, @Ip, @Fy)
                    """, new
                    {
                        hfId,
                        ufId,
                        fdId,
                        r.BankState,
                        r.BankDistrict,
                        r.BankCode,
                        r.BranchCode,
                        Ifsc = r.IfscCode,
                        acc = r.AccountNo,
                        Src = r.DataSource,
                        Ip = clientIp,
                        Fy = fy
                    }, tx);
                    bdId = await con.ExecuteScalarAsync<long>("SELECT LAST_INSERT_ID()", transaction: tx);
                }

                // 5. application number: continues the existing sequence; FOR UPDATE serialises concurrent submits
                var lastNo = await con.ExecuteScalarAsync<long?>(
                    "SELECT MAX(application_id) FROM temp_farmer_application FOR UPDATE", transaction: tx);
                long applicationId = (lastNo ?? 0) + 1;
                await con.ExecuteAsync("""
                INSERT INTO temp_farmer_application (application_id, uf_id, hf_id, fd_id, bd_id, district_code, subdistrict_code,
                    village_code, financial_year, ip_address)
                VALUES (@applicationId, @ufId, @hfId, @fdId, @bdId, @District, @SubDistrict, @Village, @Fy, @Ip)
                """, new
                {
                    applicationId,
                    ufId,
                    hfId,
                    fdId,
                    bdId,
                    District = r.DistrictCode,
                    SubDistrict = r.SubDistrictCode,
                    Village = r.VillageCode,
                    Fy = fy,
                    Ip = clientIp
                }, tx);

                // 6. temp_mas_farmer
                if (await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM temp_mas_farmer WHERE hf_id=@hfId", new { hfId }, tx) == 0)
                    await con.ExecuteAsync("""
                    INSERT INTO temp_mas_farmer (uf_id, hf_id, unique_id, po_farmercode, aadhar_consent, aadhar_number, aadhar_ref, aadhar_verified,
                        farmer_name_eng, farmer_name_hi, relation, father_name, dob, category, subcategory, gender, mobile_no, mobile_no1,
                        operation, user_id, user_type, ip_address, data_source, financial_year)
                    VALUES (@ufId, @hfId, NULL, NULL, 1, @Aadhaar, @Last4, 'N', @NameEng, @NameHi, @Relation, @Father, @Dob, @Cat, @SubCat,
                        @Gender, @Mobile, @Mobile2, 'INSERT', NULL, NULL, @Ip, @Src, @Fy)
                    """, new
                    {
                        ufId,
                        hfId,
                        Aadhaar = r.AadhaarNo,
                        Last4 = last4,
                        NameEng = r.FarmerNameEng,
                        NameHi = r.FarmerNameHi,
                        r.Relation,
                        Father = r.FatherName,
                        Dob = dob,
                        Cat = r.CategoryId,
                        SubCat = r.SubCategoryId,
                        r.Gender,
                        Mobile = r.PrimaryMobile,
                        Mobile2 = r.SecondaryMobile,
                        Ip = clientIp,
                        Src = r.DataSource,
                        Fy = fy
                    }, tx);

                // 7. temp_farmer_details
                if (await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM temp_farmer_details WHERE fd_id=@fdId AND hf_id=@hfId", new { fdId, hfId }, tx) == 0)
                    await con.ExecuteAsync("""
                    INSERT INTO temp_farmer_details (hf_id, uf_id, fd_id, fs_id, application_id, membership_no, district_code, village_code,
                        address, house_no, ward_no, pincode, data_source, rheo_id, created_by, ip_address, financial_year)
                    VALUES (@hfId, @ufId, @fdId, @FsId, @applicationId, @Membership, @District, @Village, @Address, @House, @Ward, @Pin,
                        @Src, NULL, NULL, @Ip, @Fy)
                    """, new
                    {
                        hfId,
                        ufId,
                        fdId,
                        r.FsId,
                        applicationId,
                        Membership = r.MembershipNo,
                        District = r.DistrictCode,
                        Village = r.VillageCode,
                        r.Address,
                        House = r.HouseNo,
                        Ward = r.WardNo,
                        Pin = r.PinCode,
                        Src = r.DataSource,
                        Ip = clientIp,
                        Fy = fy
                    }, tx);

                // 8. temp_bank_details
                if (await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM temp_bank_details WHERE hf_id=@hfId AND account_no=@acc", new { hfId, acc = r.AccountNo }, tx) == 0)
                    await con.ExecuteAsync("""
                    INSERT INTO temp_bank_details (hf_id, uf_id, fd_id, bd_id, application_id, bank_state, bank_district, bank_code,
                        branch_code, ifsc_code, account_no, data_source, rheo_id, created_by, ipaddress, financial_year)
                    VALUES (@hfId, @ufId, @fdId, @bdId, @applicationId, @BankState, @BankDistrict, @BankCode, @BranchCode, @Ifsc, @acc,
                        @Src, NULL, NULL, @Ip, @Fy)
                    """, new
                    {
                        hfId,
                        ufId,
                        fdId,
                        bdId,
                        applicationId,
                        r.BankState,
                        r.BankDistrict,
                        r.BankCode,
                        r.BranchCode,
                        Ifsc = r.IfscCode,
                        acc = r.AccountNo,
                        Src = r.DataSource,
                        Ip = clientIp,
                        Fy = fy
                    }, tx);

                // 9. temp_land_details: one row per chosen khasra, taken from Bhuiyan
                foreach (var l in land.Rows)
                    await con.ExecuteAsync("""
                    INSERT INTO temp_land_details (fd_id, uf_id, hf_id, application_id, ownername, fathername, village_code, sinchit_asinchit,
                        booklet_no, sichai_id, patwari_halka, khasra_no, basra_no, area, serarch_bykhasra_no, rheo_id, operation, is_verified,
                        ownertype, bhuiyanlastupdatedon, ip_address, financial_year, is_joint_khasra, created_by, village_type, is_girdawari)
                    VALUES (@fdId, @ufId, @hfId, @applicationId, @Owner, @Father, @Village, @Sinchit, @Booklet, @Sichai, @Halka, @Khasra, @Basra,
                        @Area, @Searched, NULL, 'INSERT', 1, @OwnerType, @Updated, @Ip, @Fy, @Joint, NULL, 'RG', 'N')
                    """, new
                    {
                        fdId,
                        ufId,
                        hfId,
                        applicationId,
                        Owner = l.OwnerName,
                        Father = l.FatherName,
                        Village = l.VillageCode,
                        Sinchit = l.SinchitAsinchit,
                        Booklet = l.BookletNo,
                        Sichai = l.SichaiId,
                        Halka = l.PatwariHalka,
                        Khasra = l.KhasraNo,
                        Basra = l.BasraNo,
                        Area = l.FarmSize,
                        Searched = l.SearchedKhasraNo,
                        OwnerType = l.OwnerType,
                        Updated = l.BhuiyanLastUpdatedOn,
                        Ip = clientIp,
                        Fy = fy,
                        Joint = l.IsJoint ? 1 : 0
                    }, tx);

                // 10. temp_scheme_details (one row) + temp_scheme_khasra_details
                var s = r.Scheme;
                await con.ExecuteAsync("""
                INSERT INTO temp_scheme_details (application_id, village_code, financial_year, scheme_type, scheme_id, component_id,
                    component_type_id, sub_component_id, quantity, area, khasra_no, fd_id, hf_id, uf_id, ip_address, created_by)
                VALUES (@applicationId, @Village, @Fy, @SchemeTypeId, @SchemeId, @ComponentId, @ComponentTypeId, @SubComponentId,
                    @Quantity, @Area, @KhasraCsv, @fdId, @hfId, @ufId, @Ip, NULL)
                """, new
                {
                    applicationId,
                    Village = s.VillageCode,
                    Fy = fy,
                    s.SchemeTypeId,
                    s.SchemeId,
                    s.ComponentId,
                    s.ComponentTypeId,
                    s.SubComponentId,
                    s.Quantity,
                    s.Area,
                    KhasraCsv = string.Join(",", schemeKhasras),
                    fdId,
                    hfId,
                    ufId,
                    Ip = clientIp
                }, tx);
                var sdId = await con.ExecuteScalarAsync<long>("SELECT LAST_INSERT_ID()", transaction: tx);

                foreach (var k in schemeKhasras)
                    await con.ExecuteAsync("""
                    INSERT INTO temp_scheme_khasra_details (scheme_id, component_id, khasra_no, sd_id, uf_id, hf_id, fd_id, created_by,
                        ip_address, rheo_id, village_code, financial_year)
                    VALUES (@SchemeId, @ComponentId, @Khasra, @sdId, @ufId, @hfId, @fdId, NULL, @Ip, NULL, @Village, @Fy)
                    """, new
                    {
                        s.SchemeId,
                        s.ComponentId,
                        Khasra = k,
                        sdId,
                        ufId,
                        hfId,
                        fdId,
                        Ip = clientIp,
                        Village = s.VillageCode,
                        Fy = fy
                    }, tx);

                // 11. crops (optional)
                foreach (var c in r.Crops)
                    await con.ExecuteAsync("""
                    INSERT INTO temp_crop_details (application_id, village_code, khasra_no, crop_season, crop_code, ccrop_veriety, ccrop_area,
                        crop_category, financial_year, is_seed, is_join, sd_id, fd_id, hf_id, uf_id, ip_address, created_by)
                    VALUES (@applicationId, @Village, @Khasra, @Season, @Crop, @Variety, @Area, @Category, @Fy, @IsSeed, @IsJoin,
                        @sdId, @fdId, @hfId, @ufId, @Ip, NULL)
                    """, new
                    {
                        applicationId,
                        Village = c.VillageCode,
                        Khasra = c.KhasraNo.Replace('-', '/'),
                        Season = c.CropSeason,
                        Crop = c.CropCode,
                        c.Variety,
                        c.Area,
                        Category = c.CropCategory,
                        Fy = fy,
                        IsSeed = c.IsSeed ? 1 : 0,
                        IsJoin = c.IsJoint ? 1 : 0,
                        sdId,
                        fdId,
                        hfId,
                        ufId,
                        Ip = clientIp
                    }, tx);

                // 12. machinery (optional)
                foreach (var m in r.Machinery)
                    await con.ExecuteAsync("""
                    INSERT INTO temp_machinary_self_owned (application_id, village_code, financial_year, machinary_id, machinary_category,
                        quantity, fd_id, hf_id, uf_id, rheo_id, ip_address, created_by)
                    VALUES (@applicationId, @Village, @Fy, @MachineryId, @Category, @Quantity, @fdId, @hfId, @ufId, NULL, @Ip, NULL)
                    """, new
                    {
                        applicationId,
                        Village = m.VillageCode,
                        Fy = fy,
                        m.MachineryId,
                        Category = m.MachineryCategory,
                        m.Quantity,
                        fdId,
                        hfId,
                        ufId,
                        Ip = clientIp
                    }, tx);

                tx.Commit();
                return Result<SubmitApplicationResult>.Success(
                    new() { UfId = ufId, ApplicationId = applicationId });
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                tx.Rollback();
                return Fail("An application for this farmer already exists.");
            }
            catch (Exception ex)
            {
                tx.Rollback();
                logger.LogError(ex, "Public application submit failed");   // never log Aadhaar or account numbers
                return Fail("Problem saving the application, please try again.");
            }
        }
        finally
        {
            await con.ExecuteAsync("SELECT RELEASE_LOCK(@n)", new { n = lockName });
        }

        static Result<SubmitApplicationResult> Fail(string m) => Result<SubmitApplicationResult>.Failure(m);
    }

    public async Task<Result<ApplicationDetailDto>> GetApplicationDetailAsync(long applicationId)
    {
        try
        {
            using var con = dbFactory.CreateConnection(HortiDb.Bts);
            var p = new { id = applicationId };

            var basic = await con.QueryFirstOrDefaultAsync<ApplicationBasicDto>("""
            SELECT fa.application_id AS ApplicationId, fa.created_at AS ApplicationDate, fa.uf_id AS UfId,
                   b.farmer_name_eng AS FarmerNameEng, b.farmer_name_hi AS FarmerNameHi, b.relation AS Relation,
                   b.father_name AS FatherName, b.dob AS Dob, b.gender AS Gender,
                   b.mobile_no AS MobileNo, b.mobile_no1 AS MobileNo1,
                   RIGHT(b.aadhar_number, 4) AS AadhaarLast4,
                   b.category AS Category, b.subcategory AS Subcategory
            FROM temp_farmer_application fa
            JOIN temp_mas_farmer b ON b.hf_id = fa.hf_id
            WHERE fa.application_id = @id
            LIMIT 1
            """, p);
            if (basic is null) return Result<ApplicationDetailDto>.Failure("Application not found.");

            static string? Mask(string? s) => string.IsNullOrWhiteSpace(s) || s.Length <= 4 ? s : new string('X', s.Length - 4) + s[^4..];
            basic.MobileNo = Mask(basic.MobileNo);
            basic.MobileNo1 = Mask(basic.MobileNo1);

            var dto = new ApplicationDetailDto { Basic = basic };

            // status (assumption: 0 = pending, 1 = approved)
            dto.Status = await con.QueryFirstAsync<ApplicationStatusDto>("""
            SELECT rheo_approval_status AS RheoStatus, rheo_remark AS RheoRemark,
                   ddh_approval_status AS DdhStatus, ddh_remark AS DdhRemark
            FROM temp_farmer_application WHERE application_id = @id
            """, p);

            dto.Addresses = (await con.QueryAsync<ApplicationAddressDto>("""
            SELECT a.house_no AS HouseNo, a.ward_no AS WardNo, a.address AS Address, a.pincode AS Pincode,
                   rv.village_name AS VillageName, rb.BlockNameEng AS SubdistrictName, rv.DistrictName AS DistrictName
            FROM temp_farmer_application fa
            JOIN temp_farmer_details a ON a.fd_id = fa.fd_id
            LEFT JOIN rev_villages rv ON rv.village_code = a.village_code
            LEFT JOIN rev_block rb ON rb.subdistrict_code = rv.SubDistrictCodeCensus
            WHERE fa.application_id = @id
            LIMIT 5
            """, p)).ToList();

            dto.Banks = (await con.QueryAsync<ApplicationBankDto>("""
            SELECT bd.bank_state AS BankState, mb.bank_name AS BankName, mb.branch_name AS BranchName,
                   bd.ifsc_code AS IfscCode,
                   CONCAT(REPEAT('X', GREATEST(CHAR_LENGTH(bd.account_no) - 4, 0)), RIGHT(bd.account_no, 4)) AS AccountNoMasked,
                   (SELECT rv2.DistrictName FROM rev_villages rv2 WHERE rv2.DistCodeCensus = bd.bank_district LIMIT 1) AS DistrictName
            FROM temp_farmer_application fa
            JOIN temp_bank_details bd ON bd.bd_id = fa.bd_id
            LEFT JOIN mas_bankbranch mb ON mb.branch_code = bd.branch_code
            WHERE fa.application_id = @id
            LIMIT 5
            """, p)).ToList();

            var lands = (await con.QueryAsync<ApplicationLandDto>("""
            SELECT mv.village_name AS VillageName, ld.OwnerName AS OwnerName, ld.FatherName AS FatherName,
                   ld.ownertype AS OwnerType, ld.patwari_halka AS PatwariHalka, ld.khasra_no AS KhasraNo, ld.area AS Area
            FROM temp_land_details ld
            LEFT JOIN rev_villages mv ON mv.village_code = ld.village_code
            WHERE ld.application_id = @id
            ORDER BY ld.ld_id
            """, p)).ToList();

            dto.Schemes = (await con.QueryAsync<ApplicationSchemeDto>("""
            SELECT v.village_name AS VillageName, t.scheme_name AS SchemeTypeName, ms.scheme_name AS SchemeName,
                   mc.cname AS ComponentName, s.khasra_no AS KhasraNo, s.area AS Area, s.quantity AS Quantity
            FROM temp_scheme_details s
            LEFT JOIN mas_scheme_horti ms ON ms.s_id = s.scheme_id
            LEFT JOIN mas_component_horti mc ON mc.c_id = s.component_id
            LEFT JOIN (SELECT m.s_id, m.scheme_name FROM mas_scheme_horti m WHERE m.st_id = 0) t ON t.s_id = s.scheme_type
            LEFT JOIN view_all_villages v ON v.village_code = s.village_code
            WHERE s.application_id = @id
            """, p)).ToList();

            dto.Crops = (await con.QueryAsync<ApplicationCropDto>("""
            SELECT v.village_name AS VillageName, cd.khasra_no AS KhasraNo, mcc.subcrop AS CropCategoryName,
                   mc.crop_name_en AS CropNameEn, mc.crop_name_hi AS CropNameHi, cd.ccrop_veriety AS Variety,
                   cd.crop_season AS Season, cd.ccrop_area AS Area
            FROM temp_crop_details cd
            LEFT JOIN mas_crop mc ON mc.crop_code = cd.crop_code
            LEFT JOIN mas_crop_categorys mcc ON mcc.id = cd.crop_category
            LEFT JOIN view_all_villages v ON v.village_code = cd.village_code
            WHERE cd.application_id = @id
            """, p)).ToList();

            dto.Machinery = (await con.QueryAsync<ApplicationMachineryDto>("""
            SELECT v.village_name AS VillageName, i.item_name_en AS ItemNameEn, i.item_name_hi AS ItemNameHi,
                   ic.itemcategory_name_en AS CategoryNameEn, ic.itemcategory_name_hi AS CategoryNameHi, m.quantity AS Quantity
            FROM temp_machinary_self_owned m
            LEFT JOIN view_all_villages v ON v.village_code = m.village_code
            LEFT JOIN mas_item i ON i.item_code = m.machinary_id
            LEFT JOIN mas_itemcategory ic ON ic.itemcategory_code = m.machinary_category
            WHERE m.application_id = @id
            """, p)).ToList();

            // like Angular: show only khasras used in the scheme or crops (fall back to all)
            var used = dto.Schemes
                .SelectMany(s => (s.KhasraNo ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                .Concat(dto.Crops.Select(c => c.KhasraNo ?? ""))
                .ToHashSet();
            var usedLands = lands.Where(l => used.Contains(l.KhasraNo ?? "")).ToList();
            dto.Lands = usedLands.Count > 0 ? usedLands : lands;

            return Result<ApplicationDetailDto>.Success(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load application detail {ApplicationId}", applicationId);
            return Result<ApplicationDetailDto>.Failure("Could not load the application.");
        }
    }

    public async Task<bool> ApplicationMatchesLast4Async(long applicationId, string last4)
    {
        if (last4.Length != 4 || !last4.All(char.IsDigit)) return false;
        using var con = dbFactory.CreateConnection(HortiDb.Bts);
        var n = await con.ExecuteScalarAsync<int>("""
        SELECT COUNT(*)
        FROM temp_farmer_application fa
        JOIN temp_mas_farmer b ON b.hf_id = fa.hf_id
        WHERE fa.application_id = @id AND RIGHT(b.aadhar_number, 4) = @last4
        """, new { id = applicationId, last4 });
        return n > 0;
    }
}