using Contracts;
using Entities.ConfigurationModels;
using LoggerService;
using Repository;
using Service;
using Service.Contracts;

namespace Api.Extensions;

public static class ServiceExtensions
{
    public static void ConfigureCors(this IServiceCollection services) =>
        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", builder =>
                builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
        });

    public static void ConfigureLoggerService(this IServiceCollection services) =>
        services.AddSingleton<ILoggerManager, LoggerManager>();

    public static void ConfigureSnowflakeConnection(this IServiceCollection services, IConfiguration configuration)
    {
        var snowflakeConfig = new SnowflakeConfiguration();
        configuration.Bind(snowflakeConfig.Section, snowflakeConfig);

        // var privateKey = File.ReadAllText(snowflakeConfig.PrivateKeyPath!);


        var connectionString =
            $"ACCOUNT={snowflakeConfig.Account};" +
            $"USER={snowflakeConfig.User};" +
            $"DB={snowflakeConfig.Db};" +
            $"WAREHOUSE={snowflakeConfig.Warehouse};" +
            $"SCHEMA={snowflakeConfig.Schema};" +
            $"AUTHENTICATOR=snowflake_jwt;" +
            $"PRIVATE_KEY_PWD={Environment.GetEnvironmentVariable("SNOWFLAKE_PRIVATE_KEY_PASSWORD")};" +
            $"PRIVATE_KEY_FILE={snowflakeConfig.PrivateKeyPath};";

        services.AddSingleton<IDbConnectionFactory>(_ =>
            new SnowflakeConnectionFactory(connectionString));
    }

    public static void ConfigureRepositoryManager(this IServiceCollection services) =>
        services.AddScoped<IRepositoryManager, RepositoryManager>();

    public static void ConfigureServiceManager(this IServiceCollection services) =>
        services.AddScoped<IServiceManager, ServiceManager>();
}
