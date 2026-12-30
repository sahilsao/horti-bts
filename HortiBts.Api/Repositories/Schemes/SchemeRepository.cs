using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Schemes;
using MySqlConnector;
using System.Data;

namespace HortiBts.Api.Repositories.Schemes
{

    public class SchemeRepository(MySqlConnectionFactory dbFactory, IWebHostEnvironment env)
    {
        public async Task<Result<List<SchemeDto>>> GetSchemesByTypeAsync(int stId)
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string Sql = @"
                SELECT
                ms.s_id            AS SchemeId,
                ms.scheme_name     AS SchemeName,
                ms.scheme_name_en  AS SchemeNameEn,
                ms.scheme_code     AS SchemeCode,
                ms.st_id           AS SchemeTypeId,
                st.scheme_name     AS SchemeTypeHi,
                st.scheme_name_en  AS SchemeTypeEn,
                ms.description_hi  AS SchemeDescriptionHi,
                ms.description_en  AS SchemeDescriptionEn,
                ms.isbeneficiary   AS IsBeneficiary,
                CASE WHEN ms.flag = 'Y' THEN 1 ELSE 0 END AS Flag
                FROM mas_scheme_horti ms
                INNER JOIN mas_scheme_horti st ON st.s_id = ms.st_id
                WHERE ms.flag = 'Y'
              AND ms.isbeneficiary = 'Y'
              AND ms.st_id = @StId";

            var schemes = await connection.QueryAsync<SchemeDto>(Sql, new { StId = stId });
            return Result<List<SchemeDto>>.Success(schemes.ToList());

        }
        public async Task<Result<List<SchemeTypeDto>>> GetSchemesTypesAsync()
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT 
                    ms.s_id AS SchemeId,
                    ms.scheme_name AS SchemeName,
                    ms.scheme_name_en AS SchemeNameEn,
                    ms.scheme_code AS SchemeCode,
                    ms.s_id AS SchemeTypeId,
                    ms.scheme_name AS SchemeTypeName,
                    ms.scheme_name_en AS SchemeTypeNameEn
                FROM mas_scheme_horti ms
                WHERE ms.flag='Y'
                AND ms.st_id=0
                """;
            var result = await connection.QueryAsync<SchemeTypeDto>(sql);
            return Result<List<SchemeTypeDto>>.Success(result.ToList());

        }

        public async Task<Result<List<SchemeDto>>> GetSchemesListAsync()
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT                     
                    ms.s_id  AS SchemeId,
                    ms.st_id AS SchemeTypeId,
                    st.scheme_name  AS SchemeTypeHi,
                    st.scheme_name_en  AS SchemeTypeEn,
                    ms.scheme_name AS SchemeName,
                    ms.scheme_name_en AS SchemeNameEn,
                    ms.description_hi AS SchemeDescriptionHi,
                    ms.description_en AS SchemeDescriptionEn,
                    ms.isbeneficiary AS Isbeneficiary,
                    ms.flag AS Flag
                FROM mas_scheme_horti ms
                INNER
                JOIN mas_scheme_horti st ON st.s_id=ms.st_id
                WHERE ms.flag='Y'
                AND ms.st_id<>0 
                """;
            var result = await connection.QueryAsync<SchemeDto>(sql);
            return Result<List<SchemeDto>>.Success(result.ToList());

        }

        public async Task<Result<int>> SaveSchemeAsync(AddSchemeDto dto, IFormFile? file, string userId, string clientIp)
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);

            if (connection.State != ConnectionState.Open)
                connection.Open();

            using var transaction = connection.BeginTransaction();


            const string insertSql = @"
                INSERT INTO mas_scheme_horti
                    (st_id, scheme_name, scheme_name_en, description_hi, description_en,
                     isbeneficiary, flag, created_by, ip_address)
                VALUES
                    (@SchemeTypeId, @SchemeName, @SchemeNameEn, @SchemeDescriptionHi, @SchemeDescriptionEn,
                     'N', 'Y', @UserId, @IpAddress);
                SELECT LAST_INSERT_ID();";

            var insertedSchemeId = await connection.ExecuteScalarAsync<int>(insertSql, new
            {
                dto.SchemeTypeId,
                dto.SchemeName,
                dto.SchemeNameEn,
                dto.SchemeDescriptionHi,
                dto.SchemeDescriptionEn,
                UserId = userId,
                IpAddress = clientIp
            }, transaction);

            if (file is not null)
            {
                var savedPath = await SaveFileToDiskAsync(file, insertedSchemeId);

                const string filePathSql = @"
                    INSERT INTO mas_scheme_file_path (scheme_id, path, file_name, created_by, ip_address)
                    VALUES (@SchemeId, @Path, @FileName, @UserId, @IpAddress);";

                await connection.ExecuteAsync(filePathSql, new
                {
                    SchemeId = insertedSchemeId,
                    Path = savedPath.Path,
                    FileName = savedPath.FileName,
                    UserId = userId,
                    IpAddress = clientIp
                }, transaction);
            }

            transaction.Commit();
            return Result<int>.Success(insertedSchemeId);

        }

        public async Task<Result<int>> UpdateSchemeAsync(AddSchemeDto dto, IFormFile? file, string userId, string clientIp)
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);

            if (connection.State != ConnectionState.Open)
                connection.Open();

            using var transaction = connection.BeginTransaction();


            const string updateSql = @"
                UPDATE mas_scheme_horti
                SET st_id = @SchemeTypeId,
                    scheme_name = @SchemeName,
                    scheme_name_en = @SchemeNameEn,
                    description_hi = @SchemeDescriptionHi,
                    description_en = @SchemeDescriptionEn,
                    updated_by = @UserId,
                    updated_ip_address = @IpAddress
                WHERE s_id = @SchemeId;";

            var rows = await connection.ExecuteAsync(updateSql, new
            {
                dto.SchemeId,
                dto.SchemeTypeId,
                dto.SchemeName,
                dto.SchemeNameEn,
                dto.SchemeDescriptionHi,
                dto.SchemeDescriptionEn,
                UserId = userId,
                IpAddress = clientIp
            }, transaction);

            if (rows == 0)
            {
                transaction.Rollback();
                return Result<int>.Failure("Scheme not found for update.");
            }

            if (file is not null)
            {
                var savedPath = await SaveFileToDiskAsync(file, dto.SchemeId!.Value);

                // deactivate any existing active file record(s) for this scheme
                const string deactivateSql = @"
                    UPDATE mas_scheme_file_path
                    SET flag = 0,
                        updated_by = @UserId,
                        updated_ip_address = @IpAddress
                    WHERE scheme_id = @SchemeId
                      AND flag = 1;";

                await connection.ExecuteAsync(deactivateSql, new
                {
                    SchemeId = dto.SchemeId!.Value,
                    UserId = userId,
                    IpAddress = clientIp
                }, transaction);

                // insert the new file as the active record
                const string insertFileSql = @"
                    INSERT INTO mas_scheme_file_path (scheme_id, path, file_name, created_by, ip_address, flag)
                    VALUES (@SchemeId, @Path, @FileName, @UserId, @IpAddress, 1);";

                await connection.ExecuteAsync(insertFileSql, new
                {
                    SchemeId = dto.SchemeId!.Value,
                    Path = savedPath.Path,
                    FileName = savedPath.FileName,
                    UserId = userId,
                    IpAddress = clientIp
                }, transaction);
            }

            transaction.Commit();
            return Result<int>.Success(dto.SchemeId!.Value);

        }

        public async Task<Result<bool>> UpdateBeneficiaryFlagAsync(int schemeId, bool flag, string userId, string clientIp)
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);

            const string sql = @"
            UPDATE mas_scheme_horti
            SET isbeneficiary = @Flag, updated_by = @UserId
            WHERE s_id = @SchemeId;";


            var rows = await connection.ExecuteAsync(sql, new
            {
                SchemeId = schemeId,
                Flag = flag ? "Y" : "N",
                UserId = userId,
                IpAddress = clientIp
            });

            return rows > 0 ? Result<bool>.Success(true) : Result<bool>.Failure("Scheme not found.");

        }

        public async Task<Result<bool>> UpdateActiveFlagAsync(int schemeId, bool flag, string userId, string clientIp)
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);

            const string sql = @"
            UPDATE mas_scheme_horti
            SET flag = @Flag, updated_by = @UserId
            WHERE s_id = @SchemeId;";


            var rows = await connection.ExecuteAsync(sql, new
            {
                SchemeId = schemeId,
                Flag = flag ? "Y" : "N",
                UserId = userId,
                IpAddress = clientIp
            });

            return rows > 0 ? Result<bool>.Success(true) : Result<bool>.Failure("Scheme not found.");

        }

        private const string TargetFolderName = "scheme_files";
        private async Task<(string FileName, string Path)> SaveFileToDiskAsync(IFormFile file, int schemeId)
        {
            var uploadDir = Path.Combine(env.WebRootPath, "docs", TargetFolderName);

            Directory.CreateDirectory(uploadDir);

            var sanitizedName = SafeFileName(file.FileName);

            var savedFileName = $"{schemeId}_{sanitizedName}";

            var fullPath = Path.Combine(uploadDir, savedFileName);

            await using var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);

            await file.CopyToAsync(stream);

            var dbPath = Path.Combine(TargetFolderName, savedFileName);

            return (sanitizedName, dbPath);
        }

        private static string SafeFileName(string fileName)
        {
            var invalidChars = Path.GetInvalidFileNameChars();

            var cleaned = new string(fileName.Where(c => !invalidChars.Contains(c)).ToArray());

            return string.IsNullOrWhiteSpace(cleaned) ? "file.pdf" : cleaned;
        }
    }

}
