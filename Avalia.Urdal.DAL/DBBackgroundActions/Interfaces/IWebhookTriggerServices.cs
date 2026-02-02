using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface IWebhookTriggerServices
    {
        /// <summary>
        /// Triggers webhooks for a specific entity. This method is called by Hangfire background jobs.
        /// </summary>
        /// <param name="dbName">Database name</param>
        /// <param name="connectionStringId">Connection string identifier</param>
        /// <param name="moduleName">Module name (Customer, Order, etc.)</param>
        /// <param name="eventType">Event type (Create, Update, Delete)</param>
        /// <param name="entityId">ID of the entity</param>
        /// <param name="entityTypeName">Type name of the entity for data retrieval</param>
        Task TriggerWebhooksForEntity(string dbName, string connectionStringId, string moduleName, string eventType, int entityId, string entityTypeName);
    }
}
