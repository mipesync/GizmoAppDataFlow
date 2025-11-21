using Gizmo.DAL.Contexts;
using GizmoAppDataFlow.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GizmoAppDataFlow.Factories;

public class DbContextFactory : IDbContextFactory
{
    private readonly IConfiguration _configuration;
    private readonly DatabaseSettings _dbSettings;

    public DbContextFactory(IConfiguration configuration)
    {
        _configuration = configuration;
        _dbSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>();
    }

    public DefaultDbContext Create(string connectionStringName)
    {
        var connectionString = _configuration.GetConnectionString(connectionStringName);
        var optionsBuilder = new DbContextOptionsBuilder<DefaultDbContext>();
        
        var databaseType = GetDatabaseType(connectionStringName);
        
        switch (databaseType)
        {
            case "SqlServer":
                optionsBuilder.UseSqlServer(connectionString);
                break;
            case "PostgreSQL":
            default:
                optionsBuilder.UseNpgsql(connectionString);
                break;
        }
        
        return new DefaultDbContext(optionsBuilder.Options);
    }

    private string GetDatabaseType(string connectionStringName)
    {
        if (_dbSettings?.ConnectionMappings?.TryGetValue(connectionStringName, out var dbType) == true)
        {
            return dbType;
        }
        
        return _dbSettings?.DefaultDatabaseType ?? "PostgreSQL";
    }
}

public class DatabaseSettings
{
    public string DefaultDatabaseType { get; set; } = "PostgreSQL";
    public Dictionary<string, string> ConnectionMappings { get; set; } = new();
}