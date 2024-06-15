namespace Avalia.Urdal.DTO
{
    public interface ITenantProvider
    {
        string GetConnectionStringId();
        string GetDBName();
        string GetDomain();
        int GetUserId();
    }
}
