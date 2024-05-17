namespace Avalia.Urdal.DTO
{
    public interface ITenantProvider
    {
        string GetDBName();
        string GetDomain();
        int GetUserId();
    }
}
