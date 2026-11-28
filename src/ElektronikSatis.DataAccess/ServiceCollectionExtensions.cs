using ElektronikSatis.DataAccess.Abstract;
using ElektronikSatis.DataAccess.Concrete;
using ElektronikSatis.DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ElektronikSatis.DataAccess;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ElektronikDB")
            ?? throw new InvalidOperationException("'ElektronikDB' bağlantı cümlesi bulunamadı.");

        services.AddDbContext<ElektronikDbContext>(opt =>
            opt.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(3)));

        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
