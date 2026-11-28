using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using ElektronikSatis.Business.Security;
using ElektronikSatis.Web.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace ElektronikSatis.Web.Infrastructure;

public static class WebServiceExtensions
{
    public static IServiceCollection AddWebKatmani(this IServiceCollection services)
    {
        services.AddControllersWithViews()
            .AddJsonOptions(o => o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull);

        services.AddDistributedMemoryCache();
        services.AddSession(o =>
        {
            o.Cookie.Name = "ElektronikSatis.Sepet";
            o.Cookie.HttpOnly = true;
            o.Cookie.IsEssential = true;
            o.IdleTimeout = TimeSpan.FromDays(2);
        });

        services.AddHttpContextAccessor();
        services.AddHttpClient(); // Token sayfasındaki canlı API denemesi için
        services.AddScoped<ISepetService, SessionSepetService>();
        services.AddSingleton<IGorselYukleyici, GorselYukleyici>();

        // Türkçe kültür: tarih/metin tr-TR, sayı ayrıştırma ise HTML5 <input type="number"> ile uyumlu olsun diye noktalı.
        // Para birimi gösterimi Format.Para() ile gerçek tr-TR biçiminde yapılır.
        var kultur = (CultureInfo)CultureInfo.GetCultureInfo("tr-TR").Clone();
        kultur.NumberFormat = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
        services.Configure<RequestLocalizationOptions>(o =>
        {
            o.DefaultRequestCulture = new RequestCulture(kultur, kultur);
            o.SupportedCultures = [kultur];
            o.SupportedUICultures = [kultur];
            o.RequestCultureProviders.Clear();
        });

        return services;
    }

    public static IServiceCollection AddJwtKimlikDogrulama(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtAyarlari.BolumAdi).Get<JwtAyarlari>()
                  ?? throw new InvalidOperationException("Jwt ayarları bulunamadı.");
        if (Encoding.UTF8.GetByteCount(jwt.SecretKey) < 32)
            throw new InvalidOperationException("Jwt:SecretKey en az 32 byte olmalıdır.");

        // Varsayılan şema isteğe göre seçilir: /api → JWT (Bearer), panel → oturum cookie'si
        services.AddAuthentication(PanelOturum.AkilliSema)
            .AddPolicyScheme(PanelOturum.AkilliSema, "API: JWT, Panel: oturum", o =>
                o.ForwardDefaultSelector = ctx => ctx.Request.IsApiIstegi()
                    ? JwtBearerDefaults.AuthenticationScheme
                    : PanelOturum.Sema)
            .AddCookie(PanelOturum.Sema, o =>
            {
                o.Cookie.Name = PanelOturum.CookieAdi;
                o.Cookie.HttpOnly = true;
                o.Cookie.SameSite = SameSiteMode.Strict;
                o.Cookie.IsEssential = true;
                o.ExpireTimeSpan = TimeSpan.FromHours(8);
                o.SlidingExpiration = true;
                o.LoginPath = "/Panel/Hesap/Giris";
                o.AccessDeniedPath = "/Panel/Hesap/ErisimEngellendi";
                o.Events.OnRedirectToLogin = ctx =>
                {
                    if (ctx.Request.IsAjaxIstegi()) ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    else ctx.Response.Redirect(ctx.RedirectUri);
                    return Task.CompletedTask;
                };
                o.Events.OnRedirectToAccessDenied = ctx =>
                {
                    if (ctx.Request.IsAjaxIstegi()) ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                    else ctx.Response.Redirect(ctx.RedirectUri);
                    return Task.CompletedTask;
                };
            })
            .AddJwtBearer(o =>
            {
                o.MapInboundClaims = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero, // Tolerans yok: süre dolduğu an token geçersiz
                    NameClaimType = System.Security.Claims.ClaimTypes.Name,
                    RoleClaimType = System.Security.Claims.ClaimTypes.Role
                };

                o.Events = new JwtBearerEvents
                {
                    // API istemcileri "Authorization: Bearer" header'ı, panel ise HttpOnly token cookie'si kullanır
                    // (TokenGerekliFilter). Cookie /api isteklerinde okunmaz; böylece API CSRF'e karşı kapalıdır.
                    OnMessageReceived = ctx =>
                    {
                        if (string.IsNullOrEmpty(ctx.Token) && !ctx.Request.IsApiIstegi() &&
                            ctx.Request.Cookies.TryGetValue(JwtCookie.Ad, out var token))
                            ctx.Token = token;
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();
        return services;
    }

    public static IServiceCollection AddSwaggerBelgeleri(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(o =>
        {
            o.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ElektronikSatış API",
                Version = "v1",
                Description = "Elektronik satış platformu REST API. Korumalı uç noktalar için önce " +
                              "<code>/api/auth/yonetici-giris</code> ile token alın ve <b>Authorize</b> butonuna yapıştırın."
            });

            // Sadece /api altındaki uç noktaları belgelendir (MVC controller'ları hariç)
            o.DocInclusionPredicate((_, api) => api.RelativePath?.StartsWith("api/", StringComparison.OrdinalIgnoreCase) == true);

            o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT token'ı girin (\"Bearer \" öneki olmadan)."
            });
            o.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
            });

            var xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
            if (File.Exists(xml)) o.IncludeXmlComments(xml);
        });
        return services;
    }

    public static bool IsApiIstegi(this HttpRequest request) =>
        request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase);

    public static bool IsAjaxIstegi(this HttpRequest request) =>
        request.Headers.XRequestedWith == "XMLHttpRequest";
}
