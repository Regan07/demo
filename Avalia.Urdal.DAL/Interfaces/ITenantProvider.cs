namespace Avalia.Urdal.DAL.Interfaces
{
    public interface ITenantProvider
    {
        string GetDBName();
        string GetUserName();
    }
}
