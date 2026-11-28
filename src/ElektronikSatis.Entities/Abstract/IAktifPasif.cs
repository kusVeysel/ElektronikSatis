namespace ElektronikSatis.Entities.Abstract;

/// <summary>Aktif / pasif yapılabilen varlıklar için ortak sözleşme.</summary>
public interface IAktifPasif
{
    bool AktifMi { get; set; }
}
