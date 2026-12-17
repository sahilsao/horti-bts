using MySqlConnector;

namespace HortiBts.Api.Data;

public enum HortiDb
{
    Bts,       // maps to "HortiDbConn"
    Hpmis,       // maps to "HPMISDbConn"
    Ufp,       // maps to "UfpDbConn"
    NewUfp,       // maps to "HortiDbNewUfpConn"    
    BtsLive,     // maps to "HortiDbConnLive"
    NewUfpLive,     // maps to "HortiDbNewUfpConnLive"
}

public interface IDbConnectionFactory
{
    MySqlConnection CreateConnection(HortiDb db = HortiDb.Bts);
}

public class MySqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    private static readonly Dictionary<HortiDb, string> ConnectionNames = new()
    {
        [HortiDb.Bts] = "HortiDbConn",
        [HortiDb.Hpmis] = "HpmisDbConn",
        [HortiDb.Ufp] = "UfpDbConn",
        [HortiDb.NewUfp] = "HortiDbNewUfpConn",
        [HortiDb.NewUfpLive] = "HortiDbNewUfpConnLive",
        [HortiDb.BtsLive] = "HortiDbConnLive"
    };

    public MySqlConnection CreateConnection(HortiDb db = HortiDb.Bts)
    {
        var name = ConnectionNames[db];
        var connStr = configuration.GetConnectionString(name)
            ?? throw new InvalidOperationException($"Missing ConnectionStrings:{name} in appsettings.json");
        return new MySqlConnection(connStr);
    }
}
