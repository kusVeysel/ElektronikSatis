using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Concrete;
using ElektronikSatis.Business.Security;
using ElektronikSatis.Business.Seed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ElektronikSatis.Business;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtAyarlari>(configuration.GetSection(JwtAyarlari.BolumAdi));

        services.AddSingleton<ISifreHasher, Pbkdf2SifreHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IKategoriService, KategoriService>();
        services.AddScoped<IUrunService, UrunService>();
        services.AddScoped<IMusteriService, MusteriService>();
        services.AddScoped<ISiparisService, SiparisService>();
        services.AddScoped<IYoneticiService, YoneticiService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<VeriTohumlayici>();

        return services;
    }
}
