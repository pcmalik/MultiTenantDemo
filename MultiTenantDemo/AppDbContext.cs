using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MultiTenantDemo;

public class AppDbContext : DbContext
{
    private readonly ITenantService _tenantService;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantService tenantService)
        : base(options)
    {
        _tenantService = tenantService;
    }

    public DbSet<Product> Products { get; set; }

    // This ensures that even for simple GET requests, the TenantId is set in SQL
    public async Task OpenConnectionAndSetContextAsync()
    {
        var connection = Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
        {
            await connection.OpenAsync();
        }

        var tenantId = _tenantService.GetTenantId();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            EXEC sp_set_session_context @key=N'TenantId', @value=@tenantId;";

        command.Parameters.Add(new SqlParameter("@tenantId", tenantId));

        await command.ExecuteNonQueryAsync();
    }
}