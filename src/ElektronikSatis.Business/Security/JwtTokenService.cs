using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ElektronikSatis.Business.Dtos;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ElektronikSatis.Business.Security;

public class JwtAyarlari
{
    public const string BolumAdi = "Jwt";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public int SureDakika { get; set; } = 120;
}

/// <summary>Uygulamaya özel claim adları.</summary>
public static class OzelClaimler
{
    public const string KullaniciTuru = "kullanici_turu";
}

public record TokenKullanici(int Id, string Ad, string Soyad, string Rol, string KullaniciTuru, string? Email);

public interface ITokenService
{
    TokenDto TokenUret(TokenKullanici kullanici);
}

public sealed class JwtTokenService(IOptions<JwtAyarlari> ayarlar) : ITokenService
{
    private readonly JwtAyarlari _ayarlar = ayarlar.Value;

    public TokenDto TokenUret(TokenKullanici kullanici)
    {
        var bitis = DateTime.UtcNow.AddMinutes(_ayarlar.SureDakika);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, kullanici.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
            new(ClaimTypes.Name, $"{kullanici.Ad} {kullanici.Soyad}"),
            new(ClaimTypes.GivenName, kullanici.Ad),
            new(ClaimTypes.Surname, kullanici.Soyad),
            new(ClaimTypes.Role, kullanici.Rol),
            new(OzelClaimler.KullaniciTuru, kullanici.KullaniciTuru)
        };
        if (!string.IsNullOrWhiteSpace(kullanici.Email))
            claims.Add(new Claim(ClaimTypes.Email, kullanici.Email));

        var anahtar = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_ayarlar.SecretKey));
        var token = new JwtSecurityToken(
            issuer: _ayarlar.Issuer,
            audience: _ayarlar.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: bitis,
            signingCredentials: new SigningCredentials(anahtar, SecurityAlgorithms.HmacSha256));

        return new TokenDto(
            new JwtSecurityTokenHandler().WriteToken(token),
            bitis,
            $"{kullanici.Ad} {kullanici.Soyad}",
            kullanici.Rol);
    }
}
