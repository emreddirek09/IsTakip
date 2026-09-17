namespace IsTakip.Context
{
    public interface IAutoMigrate
    {
        Task DbMigrationAsync(bool aktif);
    }
}
