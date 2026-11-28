namespace ElektronikSatis.Entities.Abstract;

/// <summary>
/// Tüm veritabanı varlıklarının ortak sözleşmesi.
/// Generic repository'nin yalnızca entity'lerle çalışmasını garanti eder.
/// </summary>
public interface IEntity
{
    int Id { get; set; }
}
