using ElektronikSatis.Business;
using ElektronikSatis.Business.Seed;
using ElektronikSatis.DataAccess;
using ElektronikSatis.DataAccess.Context;
using ElektronikSatis.Web.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------- Servisler
builder.Services
    .AddDataAccess(builder.Configuration)          // EF Core + Repository + UnitOfWork
    .AddBusiness(builder.Configuration)            // İş servisleri, JWT, şifreleme
    .AddWebKatmani()                               // MVC, oturum, sepet, yerelleştirme
    .AddJwtKimlikDogrulama(builder.Configuration)  // Panel oturumu (cookie) + JWT Bearer (API ve panel işlemleri)
    .AddSwaggerBelgeleri();                        // Swagger / OpenAPI + Bearer şeması

var app = builder.Build();

// ---------------------------------------------------------------- Veritabanı
// Migration'ları uygula ve demo verilerini ekle
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ElektronikDbContext>();
    await db.Database.MigrateAsync();
    await scope.ServiceProvider.GetRequiredService<VeriTohumlayici>().TohumlaAsync();
}

// ---------------------------------------------------------------- Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Hata");
    app.UseHsts();
}

// MVC sayfalarında 404/403 gibi durumlar için şık hata sayfası (API cevapları JSON kalır)
app.UseWhen(ctx => !ctx.Request.IsApiIstegi(),
    b => b.UseStatusCodePagesWithReExecute("/Home/Hata", "?kod={0}"));
app.UseHttpsRedirection();
app.UseRequestLocalization();

app.UseSwagger();
app.UseSwaggerUI(o =>
{
    o.SwaggerEndpoint("/swagger/v1/swagger.json", "ElektronikSatış API v1");
    o.DocumentTitle = "ElektronikSatış API";
    o.EnablePersistAuthorization();
});

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers(); // Web API (attribute routing)

app.MapAreaControllerRoute(
        name: "panel",
        areaName: "Panel",
        pattern: "Panel/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

/// <summary>Entegrasyon testleri için erişilebilir Program sınıfı.</summary>
public partial class Program;
