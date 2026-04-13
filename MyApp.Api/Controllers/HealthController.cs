using Dapper;
using Microsoft.AspNetCore.Mvc;
using MyApp.Api.Data;

namespace MyApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly SqlConnectionFactory _sql;
    private readonly MongoDbContext _mongo;

    public HealthController(SqlConnectionFactory sql, MongoDbContext mongo)
    {
        _sql = sql;
        _mongo = mongo;
    }

    [HttpGet]
    public async Task<IActionResult> Check()
    {
        var result = new Dictionary<string, object>();

        // Test MSSQL
        try
        {
            using var conn = _sql.Create();
            await conn.QuerySingleAsync<int>("SELECT 1");
            result["mssql"] = "✅ Connected";
        }
        catch (Exception ex)
        {
            result["mssql"] = $"❌ Failed: {ex.Message}";
        }

        // Test MongoDB
        try
        {
            var collections = await _mongo.GetCollection<object>("test")
                .Database
                .ListCollectionNamesAsync();
            result["mongodb"] = "✅ Connected";
        }
        catch (Exception ex)
        {
            result["mongodb"] = $"❌ Failed: {ex.Message}";
        }

        return Ok(result);
    }
}