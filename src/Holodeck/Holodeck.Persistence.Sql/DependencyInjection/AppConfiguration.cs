namespace Holodeck.Persistence.Sql.DependencyInjection;

public class AppConfiguration
{
    internal AppConfiguration()
    {
    }

    public string ConnectionString { get; set; } = string.Empty;
}
