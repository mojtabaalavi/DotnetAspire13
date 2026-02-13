using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Products.Api.Features.Products;
using Products.Domain.Products;
using Products.Infrastructure.Database;
using Products.Infrastructure.Repositories;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.DependencyInjection;

public static class HostDiExtensions
{
	public static IServiceCollection AddWebHostInfrastructure(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddHybridCache(options =>
		{
			options.DefaultEntryOptions = new HybridCacheEntryOptions
			{
				Expiration = TimeSpan.FromMinutes(10),
				LocalCacheExpiration = TimeSpan.FromMinutes(10)
			};
		});

		services.AddScoped<IProductRepository, ProductRepository>();
		services.AddScoped<IProductCartRepository, ProductCartRepository>();

		services
			.AddScoped<ProductService>();
		
		services
			.AddEfCore(configuration)
			.AddRedis(configuration);

		return services;
	}

	private static IServiceCollection AddEfCore(this IServiceCollection services, IConfiguration configuration)
	{
		var connectionString = configuration.GetConnectionString("postgres");

		services.AddDbContext<ProductDbContext>((_, options) =>
		{
			options
				.UseNpgsql(connectionString, npgsqlOptions =>
				{
					npgsqlOptions.MigrationsHistoryTable(DatabaseConsts.MigrationHistoryTable, DatabaseConsts.Schema);
				});

			options.UseSnakeCaseNamingConvention();
		});

		return services;
	}

	private static IServiceCollection AddRedis(this IServiceCollection services, IConfiguration configuration)
	{
		var redisConnectionString = configuration.GetConnectionString("cache")!;

		services.AddMemoryCache();
		
		services
			.AddStackExchangeRedisCache(options =>
			{
				options.Configuration = redisConnectionString;
			});

		return services;
	}
}
