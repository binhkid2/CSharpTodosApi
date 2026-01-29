using Npgsql;

namespace TodosApi.Infrastructure;

public static class DbConnectionFactory
{
    public static void AddDbConnection(this IServiceCollection services)
    {
        services.AddScoped<NpgsqlConnection>(_ =>
        {
            var cs = Environment.GetEnvironmentVariable("DATABASE_URL");
            if (string.IsNullOrWhiteSpace(cs))
                throw new Exception("DATABASE_URL not set");

            return new NpgsqlConnection(cs);
        });
    }
}
