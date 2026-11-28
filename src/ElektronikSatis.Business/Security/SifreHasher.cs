using System.Security.Cryptography;

namespace ElektronikSatis.Business.Security;

public interface ISifreHasher
{
    string Hashle(string sifre);
    bool Dogrula(string sifre, string hash);
}

/// <summary>
/// PBKDF2 (SHA-256, 100.000 iterasyon, 16 byte salt) ile şifre hashleme.
/// Saklama formatı: <c>{iterasyon}.{saltBase64}.{hashBase64}</c>
/// </summary>
public sealed class Pbkdf2SifreHasher : ISifreHasher
{
    private const int SaltBoyutu = 16;
    private const int HashBoyutu = 32;
    private const int Iterasyon = 100_000;
    private static readonly HashAlgorithmName Algoritma = HashAlgorithmName.SHA256;

    public string Hashle(string sifre)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltBoyutu);
        var hash = Rfc2898DeriveBytes.Pbkdf2(sifre, salt, Iterasyon, Algoritma, HashBoyutu);
        return $"{Iterasyon}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Dogrula(string sifre, string hash)
    {
        var parcalar = hash.Split('.', 3);
        if (parcalar.Length != 3 || !int.TryParse(parcalar[0], out var iterasyon))
            return false;

        try
        {
            var salt = Convert.FromBase64String(parcalar[1]);
            var beklenen = Convert.FromBase64String(parcalar[2]);
            var gercek = Rfc2898DeriveBytes.Pbkdf2(sifre, salt, iterasyon, Algoritma, beklenen.Length);
            return CryptographicOperations.FixedTimeEquals(gercek, beklenen);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
